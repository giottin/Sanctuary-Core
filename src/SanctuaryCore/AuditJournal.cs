using System.Text;
using System.Text.Json;

namespace SanctuaryCore;

public sealed record AuditEntry(DateTimeOffset Timestamp, string ActorId, string Module,
    string Action, string? TargetId, string Outcome);

/// <summary>Append-only UTC journal. Each instance serializes writes; callers fail closed on IO errors.</summary>
public sealed class AuditJournal
{
    private readonly string directory;
    private readonly TimeProvider clock;
    private readonly object gate = new();
    public AuditJournal(string directory, TimeProvider? clock = null)
    {
        this.directory = Path.GetFullPath(directory);
        this.clock = clock ?? TimeProvider.System;
    }

    public void Append(string actorId, string module, string action, string? targetId, string outcome)
    {
        Check(actorId); Check(module); Check(action); Check(outcome);
        if (targetId is not null) Check(targetId);
        lock (gate)
        {
            var now = clock.GetUtcNow();
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, now.ToString("yyyy-MM-dd") + ".jsonl");
            byte[] data = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(
                new AuditEntry(now, actorId, module, action, targetId, outcome)));
            using var stream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);
            if (stream.Length > 0)
            {
                stream.Seek(-1, SeekOrigin.End);
                bool needsBoundary = stream.ReadByte() != 10;
                stream.Seek(0, SeekOrigin.End);
                if (needsBoundary) stream.WriteByte(10);
            }
            stream.Write(data);
            stream.WriteByte(10);
            stream.Flush(flushToDisk: true);
        }
    }

    public IReadOnlyList<AuditEntry> ReadLatest(int count = 50)
    {
        if (count is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(count));
        lock (gate)
        {
            string path = Path.Combine(directory, clock.GetUtcNow().ToString("yyyy-MM-dd") + ".jsonl");
            if (!File.Exists(path)) return Array.Empty<AuditEntry>();
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            long offset = Math.Max(0, stream.Length - 262144);
            stream.Seek(offset, SeekOrigin.Begin);
            using var reader = new StreamReader(stream, Encoding.UTF8, true);
            if (offset > 0) reader.ReadLine(); // Skip a potentially partial UTF-8/JSON line.
            var entries = new Queue<AuditEntry>(count);
            while (reader.ReadLine() is { } line)
            {
                try
                {
                    var entry = JsonSerializer.Deserialize<AuditEntry>(line);
                    if (entry is null) continue;
                    if (entries.Count == count) entries.Dequeue();
                    entries.Enqueue(entry);
                }
                catch (JsonException) { } // An interrupted final write must not hide intact records.
            }
            return entries.Reverse().ToArray();
        }
    }

    private static void Check(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 256 || value.Any(char.IsControl))
            throw new ArgumentException("Audit fields must be nonempty, at most 256 characters, without control characters.");
    }
}
