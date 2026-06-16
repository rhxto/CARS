using Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Persistence.Configurations;

public class ViaggioConfiguration : IEntityTypeConfiguration<Viaggio>
{
    public void Configure(EntityTypeBuilder<Viaggio> b)
    {
        b.ToTable("viaggi");
        b.HasKey(v => v.Id);
        b.Property(v => v.LuogoPartenza).HasMaxLength(128).IsRequired();
        b.Property(v => v.LuogoArrivo).HasMaxLength(128).IsRequired();
        b.Property(v => v.Prezzo).HasPrecision(10, 2);
        b.Property(v => v.InformazioniAggiuntive).HasMaxLength(500);
        b.Property(v => v.Stato).HasConversion<string>().HasMaxLength(16);

        b.HasOne<Utente>().WithMany().HasForeignKey(v => v.ConducenteId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Veicolo>().WithMany().HasForeignKey(v => v.VeicoloId).OnDelete(DeleteBehavior.Restrict);
    }
}
