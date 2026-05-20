using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaReservas.Domain.Entities;

namespace SistemaReservas.Data.Configurations;

public class TarifaConfiguration : IEntityTypeConfiguration<Tarifa>
{
    public void Configure(EntityTypeBuilder<Tarifa> builder)
    {
        builder.ToTable("Tarifas");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.ValorNoche).HasColumnType("decimal(18,2)");
        builder.Property(t => t.ValorPersonaAdicional).HasColumnType("decimal(18,2)");

        builder.HasOne(t => t.Temporada)
               .WithMany(tp => tp.Tarifas)
               .HasForeignKey(t => t.TemporadaId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
