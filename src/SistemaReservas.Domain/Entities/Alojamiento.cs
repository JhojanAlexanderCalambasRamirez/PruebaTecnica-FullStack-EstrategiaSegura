using SistemaReservas.Domain.Enums;

namespace SistemaReservas.Domain.Entities;

public class Alojamiento
{
    public int Id { get; set; }
    public int SedeId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public TipoAlojamiento Tipo { get; set; }
    public int CapacidadMaxima { get; set; }
    public bool TieneCocineta { get; set; }
    public bool TieneBano { get; set; }
    public bool TieneTelevision { get; set; }
    public bool TieneNevera { get; set; }
    public bool TieneTerrazaComedor { get; set; }
    public bool Activo { get; set; } = true;

    public Sede Sede { get; set; } = null!;
    public ICollection<Habitacion> Habitaciones { get; set; } = [];
    public ICollection<Tarifa> Tarifas { get; set; } = [];
    public ICollection<DetalleReserva> DetallesReserva { get; set; } = [];
}
