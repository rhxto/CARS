using Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Persistence.Configurations;

public class DatiAmministrativiConfiguration : IEntityTypeConfiguration<DatiAmministrativi>
{
    public void Configure(EntityTypeBuilder<DatiAmministrativi> b)
    {
        b.ToTable("dati_amministrativi");
        b.HasKey(d => d.Id);
        b.HasIndex(d => d.UtenteId).IsUnique();
        b.Property(d => d.CodiceFiscale).HasMaxLength(16).IsRequired();
        b.Property(d => d.NumeroPatente).HasMaxLength(32).IsRequired();
        b.Property(d => d.Iban).HasMaxLength(34).IsRequired();
        b.Property(d => d.IndirizzoResidenza).HasMaxLength(128).IsRequired();
        b.HasOne<Utente>()
            .WithOne(u => u.DatiAmministrativi)
            .HasForeignKey<DatiAmministrativi>(d => d.UtenteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
