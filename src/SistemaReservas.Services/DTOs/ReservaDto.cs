using SistemaReservas.Domain.Enums;

namespace SistemaReservas.Services.DTOs;

public class ReservaDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public string NombreSede { get; set; } = string.Empty;
    public DateTime FechaReserva { get; set; }
    public DateOnly FechaLlegada { get; set; }
    public DateOnly FechaSalida { get; set; }
    public int NumeroPersonas { get; set; }
    public int NumeroHabitaciones { get; set; }
    public decimal ValorTotal { get; set; }
    public EstadoReserva Estado { get; set; }
    public List<DetalleReservaDto> Detalles { get; set; } = [];
}

public class DetalleReservaDto
{
    public string NumeroAlojamiento { get; set; } = string.Empty;
    public decimal ValorNoche { get; set; }
    public int NumeroNoches { get; set; }
    public decimal Subtotal { get; set; }
}

public class CrearReservaDto
{
    public string UserId { get; set; } = string.Empty;
    public int SedeId { get; set; }
    public DateOnly FechaLlegada { get; set; }
    public DateOnly FechaSalida { get; set; }
    public int NumeroPersonas { get; set; }
    public List<int> AlojamientosIds { get; set; } = [];
    public bool ServicioLavanderia { get; set; }
    public string? Observaciones { get; set; }
}
