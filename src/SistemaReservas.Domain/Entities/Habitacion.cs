namespace SistemaReservas.Domain.Entities;

public class Habitacion
{
    public int Id { get; set; }
    public int AlojamientoId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public bool TieneCamaDoble { get; set; }
    public int CantidadCamasSencillas { get; set; }
    public int CantidadCamarotes { get; set; }
    public bool TieneBanoPrivado { get; set; }
    public bool TieneSofaCama { get; set; }

    public Alojamiento Alojamiento { get; set; } = null!;
}
