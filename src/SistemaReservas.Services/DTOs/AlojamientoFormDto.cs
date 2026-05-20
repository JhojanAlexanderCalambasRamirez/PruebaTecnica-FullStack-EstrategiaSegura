using SistemaReservas.Domain.Enums;

namespace SistemaReservas.Services.DTOs;

public class AlojamientoFormDto
{
    public int Id { get; set; }
    public int SedeId { get; set; }
    public string NombreSede { get; set; } = string.Empty;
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
}
