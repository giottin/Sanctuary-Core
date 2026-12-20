using SanctuaryCore;
using System.Text.Json;

string root = Path.Combine(Path.GetTempPath(), "SanctuaryCore-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
int checks = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAILED: " + name);
    Console.WriteLine("PASS: " + name);
    checks++;
}
try
{
    var journal = new AuditJournal(root);
    Check(journal.ReadLatest().Count == 0, "empty journal");
    journal.Append("actor-1", "Notifications", "notice.info", "target-1", "requested");
    var reopened = new AuditJournal(root);
    Check(reopened.ReadLatest().Single().Outcome == "requested", "durable intent after reopening");
    Check(reopened.ReadLatest().Single().Timestamp.Offset == TimeSpan.Zero, "UTC timestamps");
    await Task.WhenAll(Enumerable.Range(0, 200).Select(i => Task.Run(() =>
        journal.Append("actor-1", "Test", "concurrent." + i, null, "sent"))));
    var path = Directory.GetFiles(root).Single();
    var lines = File.ReadAllLines(path);
    Check(lines.Length == 201 && lines.All(l => JsonSerializer.Deserialize<AuditEntry>(l) is not null),
        "concurrent appends preserve all complete records");
    Check(journal.ReadLatest(100).Count == 100, "result limit enforced");
    Check(journal.ReadLatest(100).Select(e => e.Action).Distinct().Count() == 100,
        "concurrent records remain distinct");
    File.AppendAllText(path, "{partial-interrupted-record");
    journal.Append("actor-1", "Test", "after-interruption", null, "sent");
    Check(journal.ReadLatest().First().Action == "after-interruption", "append recovers interrupted record boundary");
    bool rejected = false;
    try { journal.Append("actor\nforged", "Test", "invalid", null, "sent"); }
    catch (ArgumentException) { rejected = true; }
    Check(rejected, "reject control-character log injection");
    rejected = false;
    try { journal.ReadLatest(101); }
    catch (ArgumentOutOfRangeException) { rejected = true; }
    Check(rejected, "reject oversized read request");
    string record = JsonSerializer.Serialize(new AuditEntry(DateTimeOffset.UtcNow, "actor", "Test", "large", null, "sent"));
    File.WriteAllLines(path, Enumerable.Repeat(record, 4000));
    journal.Append("actor", "Test", "tail-marker", null, "sent");
    Check(new FileInfo(path).Length > 262144 && journal.ReadLatest(100).First().Action == "tail-marker",
        "bounded tail reader handles files above read window");
    foreach (string language in new[] { "fr", "en" })
    {
        Check(Texts.Get("home", language).Contains('\n'), "localized line breaks " + language);
        Check(!string.IsNullOrWhiteSpace(Texts.Get("history-unavailable", language)), "localized missing-history status " + language);
        Check(!string.IsNullOrWhiteSpace(Texts.Get("denied", language)), "localized access denial " + language);
    }
    Console.WriteLine($"{checks} checks passed. No Eco server behavior was simulated or tested.");
}
finally
{
    Directory.Delete(root, recursive: true);
}
