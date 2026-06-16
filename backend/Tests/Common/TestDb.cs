using Api.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Tests.Common;

/// <summary>
/// Crea un ContestoCarSharing su SQLite in-memory. La connessione resta aperta finché
/// l'oggetto vive: chiuderla cancella lo schema. Usare con `using`.
/// </summary>
public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _conn;
    public ContestoCarSharing Ctx { get; }

    public TestDb()
    {
        _conn = new SqliteConnection("DataSource=:memory:");
        _conn.Open();
        var options = new DbContextOptionsBuilder<ContestoCarSharing>()
            .UseSqlite(_conn)
            .Options;
        Ctx = new ContestoCarSharing(options);
        Ctx.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Ctx.Dispose();
        _conn.Dispose();
    }
}
