namespace SistemaReservas.Domain.Entities;

public class Tarifa
{
    public int Id { get; set; }
    public int AlojamientoId { get; set; }
    public int TemporadaId { get; set; }
    public int PersonasMinimas { get; set; }
    public int PersonasMaximas { get; set; }
    public decimal ValorNoche { get; set; }
    public decimal ValorPersonaAdicional { get; set; }

    public Alojamiento Alojamiento { get; set; } = null!;
    public Temporada Temporada { get; set; } = null!;
}
