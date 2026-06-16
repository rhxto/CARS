using Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Persistence.Configurations;

public class RecensioneConfiguration : IEntityTypeConfiguration<Recensione>
{
    public void Configure(EntityTypeBuilder<Recensione> b)
    {
        b.ToTable("recensioni");
        b.HasKey(r => r.Id);
        b.Property(r => r.Commento).HasMaxLength(500);

        // Restrict su tutte le FK: due FK verso Utente -> evita "multiple cascade paths".
        b.HasOne<Viaggio>().WithMany().HasForeignKey(r => r.ViaggioId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Utente>().WithMany().HasForeignKey(r => r.AutoreId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Utente>().WithMany().HasForeignKey(r => r.DestinatarioId).OnDelete(DeleteBehavior.Restrict);
    }
}
