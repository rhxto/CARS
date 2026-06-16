using Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Persistence.Configurations;

public class VeicoloConfiguration : IEntityTypeConfiguration<Veicolo>
{
    public void Configure(EntityTypeBuilder<Veicolo> b)
    {
        b.ToTable("veicoli");
        b.HasKey(v => v.Id);
        b.Property(v => v.Targa).IsFixedLength().HasMaxLength(7).IsRequired();
        b.Property(v => v.Marca).HasMaxLength(32).IsRequired();
        b.Property(v => v.Modello).HasMaxLength(32).IsRequired();
        b.Property(v => v.Tipo).HasConversion<string>().HasMaxLength(16);
        b.HasOne<Utente>()
            .WithMany(u => u.Veicoli)
            .HasForeignKey(v => v.UtenteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
