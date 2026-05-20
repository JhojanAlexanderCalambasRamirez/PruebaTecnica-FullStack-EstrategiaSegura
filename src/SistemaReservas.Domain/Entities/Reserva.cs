using SistemaReservas.Domain.Enums;

namespace SistemaReservas.Domain.Entities;

public class Reserva
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int SedeId { get; set; }
    public DateTime FechaReserva { get; set; }
    public DateOnly FechaLlegada { get; set; }
    public DateOnly FechaSalida { get; set; }
    public int NumeroPersonas { get; set; }
    public bool ServicioLavanderia { get; set; }
    public decimal ValorTotal { get; set; }
    public EstadoReserva Estado { get; set; } = EstadoReserva.Pendiente;
    public string? Observaciones { get; set; }

    public Sede Sede { get; set; } = null!;
    public ICollection<DetalleReserva> Detalles { get; set; } = [];
}
