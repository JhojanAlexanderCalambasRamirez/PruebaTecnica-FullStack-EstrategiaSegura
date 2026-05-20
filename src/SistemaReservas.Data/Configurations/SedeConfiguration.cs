using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaReservas.Domain.Entities;

namespace SistemaReservas.Data.Configurations;

public class SedeConfiguration : IEntityTypeConfiguration<Sede>
{
    public void Configure(EntityTypeBuilder<Sede> builder)
    {
        builder.ToTable("Sedes");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Nombre).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Descripcion).HasMaxLength(2000);
        builder.Property(s => s.Ubicacion).IsRequired().HasMaxLength(200);
        builder.Property(s => s.ImagenUrl).HasMaxLength(500);

        builder.HasMany(s => s.Alojamientos)
               .WithOne(a => a.Sede)
               .HasForeignKey(a => a.SedeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
