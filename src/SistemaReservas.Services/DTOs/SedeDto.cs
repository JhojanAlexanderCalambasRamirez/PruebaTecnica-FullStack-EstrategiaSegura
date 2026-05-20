using SistemaReservas.Domain.Enums;

namespace SistemaReservas.Services.DTOs;

public class SedeDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public TipoSede Tipo { get; set; }
    public int CapacidadMaxima { get; set; }
    public string? ImagenUrl { get; set; }
    public List<AlojamientoDto> Alojamientos { get; set; } = [];
}
