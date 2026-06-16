using Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Persistence.Configurations;

public class PreferenzeViaggioConfiguration : IEntityTypeConfiguration<PreferenzeViaggio>
{
    public void Configure(EntityTypeBuilder<PreferenzeViaggio> b)
    {
        b.ToTable("preferenze_viaggio");
        b.HasKey(p => p.Id);
        b.HasIndex(p => p.UtenteId).IsUnique();
        b.HasOne<Utente>()
            .WithOne(u => u.Preferenze)
            .HasForeignKey<PreferenzeViaggio>(p => p.UtenteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
