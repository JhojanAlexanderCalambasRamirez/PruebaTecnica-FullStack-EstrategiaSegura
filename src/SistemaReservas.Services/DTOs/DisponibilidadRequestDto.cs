namespace SistemaReservas.Services.DTOs;

public class DisponibilidadRequestDto
{
    public int SedeId { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public int NumeroPersonas { get; set; }
}
