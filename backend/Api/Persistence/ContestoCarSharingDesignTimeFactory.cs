using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Api.Persistence;

/// <summary>
/// Permette a `dotnet ef` di creare il contesto a design time (per generare le migrazioni)
/// senza avviare l'intera applicazione. La connessione non viene usata per `migrations add`.
/// </summary>
public class ContestoCarSharingDesignTimeFactory : IDesignTimeDbContextFactory<ContestoCarSharing>
{
    public ContestoCarSharing CreateDbContext(string[] args)
    {
        var conn = Environment.GetEnvironmentVariable("ConnectionStrings__Default")
            ?? "Host=localhost;Port=5432;Database=cars;Username=cars;Password=cars_dev_password";
        var options = new DbContextOptionsBuilder<ContestoCarSharing>()
            .UseNpgsql(conn)
            .Options;
        return new ContestoCarSharing(options);
    }
}
