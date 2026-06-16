using Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Api.Persistence;

/// <summary>
/// DbContext dell'applicazione: mappa il modello del dominio sulle tabelle PostgreSQL.
/// Le configurazioni delle entità sono nella cartella Persistence/Configurations.
/// </summary>
public class ContestoCarSharing : DbContext
{
    public ContestoCarSharing(DbContextOptions<ContestoCarSharing> options) : base(options) { }

    public DbSet<Utente> Utenti => Set<Utente>();
    public DbSet<Veicolo> Veicoli => Set<Veicolo>();
    public DbSet<DatiAmministrativi> DatiAmministrativi => Set<DatiAmministrativi>();
    public DbSet<PreferenzeViaggio> PreferenzeViaggio => Set<PreferenzeViaggio>();
    public DbSet<Viaggio> Viaggi => Set<Viaggio>();
    public DbSet<Prenotazione> Prenotazioni => Set<Prenotazione>();
    public DbSet<Recensione> Recensioni => Set<Recensione>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContestoCarSharing).Assembly);
    }
}
