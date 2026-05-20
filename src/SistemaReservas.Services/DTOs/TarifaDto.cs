using SistemaReservas.Domain.Enums;

namespace SistemaReservas.Services.DTOs;

public class TarifaDto
{
    public int AlojamientoId { get; set; }
    public string NombreSede { get; set; } = string.Empty;
    public string NumeroAlojamiento { get; set; } = string.Empty;
    public TipoTemporada TipoTemporada { get; set; }
    public string NombreTemporada { get; set; } = string.Empty;
    public int PersonasMinimas { get; set; }
    public int PersonasMaximas { get; set; }
    public decimal ValorNoche { get; set; }
    public decimal ValorPersonaAdicional { get; set; }
}

public class CalculoTarifaDto
{
    public int SedeId { get; set; }
    public List<int> AlojamientosIds { get; set; } = [];
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public int NumeroPersonas { get; set; }
    public bool ServicioLavanderia { get; set; }
}

public class ResultadoCalculoDto
{
    public int NumeroHabitaciones { get; set; }
    public int NumeroNoches { get; set; }
    public int DiasOrdinarios { get; set; }
    public int DiasEspeciales { get; set; }
    public decimal ValorHabitaciones { get; set; }
    public decimal ValorPersonasAdicionales { get; set; }
    public decimal ValorLavanderia { get; set; }
    public decimal ValorTotal { get; set; }
    public List<DetalleCalculoDto> Detalles { get; set; } = [];
}

public class DetalleCalculoDto
{
    public string NumeroAlojamiento { get; set; } = string.Empty;
    public int NumeroNoches { get; set; }
    public decimal ValorNoche { get; set; }
    public decimal Subtotal { get; set; }
}
