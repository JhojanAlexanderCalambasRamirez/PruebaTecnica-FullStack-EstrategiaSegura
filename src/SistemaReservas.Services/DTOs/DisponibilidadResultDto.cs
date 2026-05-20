namespace SistemaReservas.Services.DTOs;

public class DisponibilidadResultDto
{
    public SedeDto Sede { get; set; } = null!;
    public List<AlojamientoDisponibleDto> Alojamientos { get; set; } = [];
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public int NumeroNoches => FechaFin.DayNumber - FechaInicio.DayNumber;
    public int NumeroPersonas { get; set; }
}

public class AlojamientoDisponibleDto
{
    public AlojamientoDto Alojamiento { get; set; } = null!;
    public bool Disponible { get; set; }
    public decimal TarifaNoche { get; set; }
    public decimal TarifaNocheEspecial { get; set; }
}
