using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

using var stream = File.OpenRead(args.Single());
using var pe = new PEReader(stream);
var metadata = pe.GetMetadataReader();
var types = metadata.TypeDefinitions.Select(h => metadata.GetTypeDefinition(h))
    .Select(t => metadata.GetString(t.Namespace) + "." + metadata.GetString(t.Name)).ToHashSet();
foreach (var required in new[] {
    "SanctuaryCore.AdminCommands", "SanctuaryCore.SourceCommands",
    "Eco.Plugins.DiscordLink.DiscordLink", "Eco.Plugins.DiscordLink.DiscordClient",
    "Eco.Plugins.DiscordLink.UserLinkManager", "Eco.Plugins.DiscordLink.DLStorage",
    "Eco.Plugins.DiscordLink.EcoCommands", "Eco.Plugins.DiscordLink.DiscordCommands" })
{
    if (!types.Contains(required)) throw new InvalidDataException("Missing integrated type: " + required);
}
if (metadata.AssemblyReferences.Any(h => metadata.GetString(metadata.GetAssemblyReference(h).Name) == "DiscordLink"))
    throw new InvalidDataException("Separate DiscordLink dependency found");
Console.WriteLine("Verified: Sanctuary Link implementation is inside SanctuaryCore.dll; no DiscordLink.dll reference.");
