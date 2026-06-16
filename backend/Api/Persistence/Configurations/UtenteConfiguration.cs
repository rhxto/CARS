using Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Persistence.Configurations;

public class UtenteConfiguration : IEntityTypeConfiguration<Utente>
{
    public void Configure(EntityTypeBuilder<Utente> b)
    {
        b.ToTable("utenti");
        b.HasKey(u => u.Id);
        b.HasIndex(u => u.Username).IsUnique();

        b.Property(u => u.Username).HasMaxLength(32).IsRequired();
        b.Property(u => u.PasswordHash).IsRequired();
        b.Property(u => u.Email).HasMaxLength(64).IsRequired();
        b.Property(u => u.Nome).HasMaxLength(32).IsRequired();
        b.Property(u => u.Cognome).HasMaxLength(32).IsRequired();
        b.Property(u => u.Biografia).HasMaxLength(500);
        b.Property(u => u.ImmagineProfilo).HasMaxLength(256);
    }
}
