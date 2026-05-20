using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaReservas.Data.Identity;
using SistemaReservas.Domain.Entities;

namespace SistemaReservas.Data.Configurations;

public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> builder)
    {
        builder.ToTable("Reservas");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.UserId).IsRequired().HasMaxLength(450);
        builder.Property(r => r.ValorTotal).HasColumnType("decimal(18,2)");
        builder.Property(r => r.Observaciones).HasMaxLength(500);

        // FK a AspNetUsers sin nav property en el domain
        builder.HasOne<ApplicationUser>()
               .WithMany()
               .HasForeignKey(r => r.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Sede)
               .WithMany()
               .HasForeignKey(r => r.SedeId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Detalles)
               .WithOne(d => d.Reserva)
               .HasForeignKey(d => d.ReservaId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
