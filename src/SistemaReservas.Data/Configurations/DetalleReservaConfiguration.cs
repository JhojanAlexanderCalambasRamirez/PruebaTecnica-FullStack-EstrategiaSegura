using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaReservas.Domain.Entities;

namespace SistemaReservas.Data.Configurations;

public class DetalleReservaConfiguration : IEntityTypeConfiguration<DetalleReserva>
{
    public void Configure(EntityTypeBuilder<DetalleReserva> builder)
    {
        builder.ToTable("DetallesReserva");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.ValorNoche).HasColumnType("decimal(18,2)");
        builder.Property(d => d.Subtotal).HasColumnType("decimal(18,2)");

        builder.HasOne(d => d.Alojamiento)
               .WithMany(a => a.DetallesReserva)
               .HasForeignKey(d => d.AlojamientoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
