using SistemaReservas.Domain.Enums;

namespace SistemaReservas.Domain.Entities;

public class Temporada
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public TipoTemporada Tipo { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }

    public ICollection<Tarifa> Tarifas { get; set; } = [];
}
