using System.ComponentModel.DataAnnotations;
using SistemaReservas.Services.DTOs;

namespace SistemaReservas.Web.ViewModels;

public class DisponibilidadViewModel
{
    [Required] [Display(Name = "Fecha de Llegada")]
    [DataType(DataType.Date)]
    public DateOnly FechaLlegada { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required] [Display(Name = "Fecha de Salida")]
    [DataType(DataType.Date)]
    public DateOnly FechaSalida { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    [Required] [Range(1, 50)] [Display(Name = "Personas")]
    public int NumeroPersonas { get; set; } = 1;

    public int SedeId { get; set; }
    public DisponibilidadResultDto? Resultado { get; set; }
}
