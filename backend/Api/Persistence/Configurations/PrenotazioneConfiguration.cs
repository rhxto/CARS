using Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Persistence.Configurations;

public class PrenotazioneConfiguration : IEntityTypeConfiguration<Prenotazione>
{
    public void Configure(EntityTypeBuilder<Prenotazione> b)
    {
        b.ToTable("prenotazioni");
        b.HasKey(p => p.Id);
        b.Property(p => p.IdTransazione).HasMaxLength(64).IsRequired();
        b.HasOne<Viaggio>().WithMany().HasForeignKey(p => p.ViaggioId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Utente>().WithMany().HasForeignKey(p => p.PasseggeroId).OnDelete(DeleteBehavior.Restrict);
    }
}
