using SistemaReservas.Domain.Enums;

namespace SistemaReservas.Services.DTOs;

public class AlojamientoDto
{
    public int Id { get; set; }
    public int SedeId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public TipoAlojamiento Tipo { get; set; }
    public int CapacidadMaxima { get; set; }
    public bool Disponible { get; set; }
    public decimal? TarifaDiaOrdinario { get; set; }
    public decimal? TarifaDiaEspecial { get; set; }
}
