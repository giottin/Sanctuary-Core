using System.Data.SQLite;

string path = Path.Combine(Path.GetTempPath(), "SanctuaryCore-SQLite-" + Guid.NewGuid().ToString("N") + ".db");
const string sample = "Historique français — 🫎\nAction enregistrée";
try
{
    using (var connection = new SQLiteConnection("Data Source=" + path))
    {
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "CREATE TABLE Probe (Id INTEGER PRIMARY KEY, Description TEXT NOT NULL)";
        command.ExecuteNonQuery();
        command.CommandText = "INSERT INTO Probe (Description) VALUES (@value)";
        command.Parameters.AddWithValue("@value", sample);
        if (command.ExecuteNonQuery() != 1) throw new Exception("Insert failed");
    }
    using (var reopened = new SQLiteConnection("Data Source=" + path))
    {
        reopened.Open();
        using var command = reopened.CreateCommand();
        command.CommandText = "SELECT Description FROM Probe WHERE Id = 1";
        if (!sample.Equals(command.ExecuteScalar())) throw new Exception("SQLite data did not survive reopening");
    }
    Console.WriteLine("Verified original SQLite " + SQLiteConnection.SQLiteVersion + " native Windows provider: UTF-8 data persisted and read after reopening.");
}
finally
{
    SQLiteConnection.ClearAllPools();
    if (File.Exists(path)) File.Delete(path);
}
