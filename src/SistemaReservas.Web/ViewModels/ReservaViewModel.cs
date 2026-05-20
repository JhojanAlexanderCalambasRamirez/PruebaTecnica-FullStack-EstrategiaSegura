using System.ComponentModel.DataAnnotations;
using SistemaReservas.Services.DTOs;

namespace SistemaReservas.Web.ViewModels;

public class CrearReservaViewModel
{
    public int SedeId { get; set; }
    public string NombreSede { get; set; } = string.Empty;

    [Required] [Display(Name = "Fecha de Llegada")]
    [DataType(DataType.Date)]
    public DateOnly FechaLlegada { get; set; }

    [Required] [Display(Name = "Fecha de Salida")]
    [DataType(DataType.Date)]
    public DateOnly FechaSalida { get; set; }

    [Required] [Range(1, 50)] [Display(Name = "Personas")]
    public int NumeroPersonas { get; set; }

    [Display(Name = "Servicio de Lavandería")]
    public bool ServicioLavanderia { get; set; }

    public List<int> AlojamientosSeleccionados { get; set; } = [];
    public string? Observaciones { get; set; }
    public ResultadoCalculoDto? Calculo { get; set; }
}
