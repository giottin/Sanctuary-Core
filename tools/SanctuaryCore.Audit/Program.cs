using System.IO.Compression;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;

if (args.Length != 2) throw new ArgumentException("Usage: audit sources.json report.json");
var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, WriteIndented = true };
var sources = JsonSerializer.Deserialize<List<Source>>(File.ReadAllText(args[0]), options)
    ?? throw new InvalidDataException("Missing sources");
using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
client.DefaultRequestHeaders.UserAgent.ParseAdd("SanctuaryCore-InteroperabilityAudit/0.1");
var reports = new List<object>();
int failures = 0;
foreach (var source in sources)
{
    try
    {
        var uri = new Uri(source.Url);
        if (uri.Scheme != "https" || uri.Host != "g-6.modapi.io" ||
            !uri.AbsolutePath.StartsWith("/v1/games/6/mods/", StringComparison.Ordinal))
            throw new InvalidDataException("Only recorded official Eco mod download URLs are accepted");
        using var response = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        await using var remote = await response.Content.ReadAsStreamAsync();
        using var archiveBytes = new MemoryStream();
        await CopyBounded(remote, archiveBytes, 64 * 1024 * 1024);
        string actualHash = Convert.ToHexString(SHA256.HashData(archiveBytes.ToArray()));
        if (!actualHash.Equals(source.Sha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Official archive differs from supplied SHA256");
        archiveBytes.Position = 0;
        using var zip = new ZipArchive(archiveBytes, ZipArchiveMode.Read);
        if (zip.Entries.Count > 5000 || zip.Entries.Sum(e => e.Length) > 128L * 1024 * 1024)
            throw new InvalidDataException("Archive resource limit exceeded");
        var entries = new List<object>();
        foreach (var entry in zip.Entries)
        {
            if (!entry.FullName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            {
                entries.Add(new { path = entry.FullName, size = entry.Length });
                continue;
            }
            using var dll = new MemoryStream();
            using (var stream = entry.Open()) await CopyBounded(stream, dll, 32 * 1024 * 1024);
            string hash = Convert.ToHexString(SHA256.HashData(dll.ToArray()));
            dll.Position = 0;
            using var pe = new PEReader(dll, PEStreamOptions.LeaveOpen);
            if (!pe.HasMetadata)
            {
                entries.Add(new { path = entry.FullName, size = entry.Length, sha256 = hash,
                    native = true, machine = pe.PEHeaders.CoffHeader.Machine.ToString() });
                continue;
            }
            var reader = pe.GetMetadataReader();
            var assembly = reader.GetAssemblyDefinition();
            string TypeName(EntityHandle handle) => handle.Kind switch
            {
                HandleKind.TypeReference => reader.GetString(reader.GetTypeReference((TypeReferenceHandle)handle).Namespace) + "." +
                    reader.GetString(reader.GetTypeReference((TypeReferenceHandle)handle).Name),
                HandleKind.TypeDefinition => reader.GetString(reader.GetTypeDefinition((TypeDefinitionHandle)handle).Namespace) + "." +
                    reader.GetString(reader.GetTypeDefinition((TypeDefinitionHandle)handle).Name),
                _ => handle.Kind.ToString()
            };
            string AttributeName(CustomAttributeHandle handle)
            {
                var ctor = reader.GetCustomAttribute(handle).Constructor;
                return ctor.Kind switch
                {
                    HandleKind.MemberReference => TypeName(reader.GetMemberReference((MemberReferenceHandle)ctor).Parent),
                    HandleKind.MethodDefinition => TypeName(reader.GetMethodDefinition((MethodDefinitionHandle)ctor).GetDeclaringType()),
                    _ => ctor.Kind.ToString()
                };
            }
            var attributes = assembly.GetCustomAttributes().Select(h =>
            {
                string name = AttributeName(h);
                string? value = null;
                if (name.EndsWith("TargetFrameworkAttribute", StringComparison.Ordinal) ||
                    name.EndsWith("AssemblyCopyrightAttribute", StringComparison.Ordinal) ||
                    name.EndsWith("AssemblyCompanyAttribute", StringComparison.Ordinal))
                {
                    var blob = reader.GetBlobReader(reader.GetCustomAttribute(h).Value);
                    if (blob.ReadUInt16() == 1) value = blob.ReadSerializedString();
                }
                return new { name, value };
            }).ToArray();
            var commands = new List<object>();
            foreach (var typeHandle in reader.TypeDefinitions)
            {
                var type = reader.GetTypeDefinition(typeHandle);
                foreach (var methodHandle in type.GetMethods())
                {
                    var method = reader.GetMethodDefinition(methodHandle);
                    string[] methodAttributes = method.GetCustomAttributes().Select(AttributeName).ToArray();
                    if (!methodAttributes.Any(a => a.EndsWith("ChatCommandAttribute", StringComparison.Ordinal) ||
                        a.EndsWith("ChatSubCommandAttribute", StringComparison.Ordinal))) continue;
                    commands.Add(new { type = TypeName(typeHandle), method = reader.GetString(method.Name),
                        attributes = methodAttributes,
                        parameters = method.GetParameters().Select(p => reader.GetParameter(p))
                            .Where(p => p.SequenceNumber > 0).Select(p => reader.GetString(p.Name)).ToArray() });
                }
            }
            entries.Add(new { path = entry.FullName, size = entry.Length, sha256 = hash, native = false,
                name = reader.GetString(assembly.Name), version = assembly.Version.ToString(),
                machine = pe.PEHeaders.CoffHeader.Machine.ToString(), attributes,
                references = reader.AssemblyReferences.Select(h => reader.GetAssemblyReference(h)).Select(a => new
                    { name = reader.GetString(a.Name), version = a.Version.ToString() }).ToArray(),
                ecoTypeReferences = reader.TypeReferences.Select(h => reader.GetTypeReference(h))
                    .Where(t => reader.GetString(t.Namespace).StartsWith("Eco.", StringComparison.Ordinal))
                    .Select(t => reader.GetString(t.Namespace) + "." + reader.GetString(t.Name)).Distinct().Order().ToArray(),
                commands });
        }
        reports.Add(new { source.Name, source.File, sha256 = actualHash, status = "metadata-inspected", entries });
        Console.WriteLine(source.Name + ": matching hash; metadata inspected without loading code.");
    }
    catch (Exception ex)
    {
        failures++;
        reports.Add(new { source.Name, source.File, status = "blocked", errorType = ex.GetType().Name,
            httpStatus = ex is HttpRequestException http ? http.StatusCode?.ToString() : null });
        Console.WriteLine(source.Name + ": blocked (" + ex.GetType().Name + ").");
    }
}
Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[1]))!);
File.WriteAllText(args[1], JsonSerializer.Serialize(new { generatedUtc = DateTimeOffset.UtcNow,
    method = "PE metadata only; no Assembly.Load, code execution or method-body decompilation", reports }, options));
return failures == 0 ? 0 : 1;

static async Task CopyBounded(Stream input, Stream output, int limit)
{
    byte[] buffer = new byte[65536];
    int read;
    int total = 0;
    while ((read = await input.ReadAsync(buffer)) > 0)
    {
        total = checked(total + read);
        if (total > limit) throw new InvalidDataException("Resource limit exceeded");
        await output.WriteAsync(buffer.AsMemory(0, read));
    }
}
public sealed record Source(string Name, string File, string Url, string Sha256);
