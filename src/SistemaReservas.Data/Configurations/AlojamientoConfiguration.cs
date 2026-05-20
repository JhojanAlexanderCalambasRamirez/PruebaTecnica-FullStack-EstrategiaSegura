using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaReservas.Domain.Entities;

namespace SistemaReservas.Data.Configurations;

public class AlojamientoConfiguration : IEntityTypeConfiguration<Alojamiento>
{
    public void Configure(EntityTypeBuilder<Alojamiento> builder)
    {
        builder.ToTable("Alojamientos");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Numero).IsRequired().HasMaxLength(10);
        builder.Property(a => a.Descripcion).HasMaxLength(1000);

        builder.HasMany(a => a.Habitaciones)
               .WithOne(h => h.Alojamiento)
               .HasForeignKey(h => h.AlojamientoId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.Tarifas)
               .WithOne(t => t.Alojamiento)
               .HasForeignKey(t => t.AlojamientoId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
