using SistemaReservas.Services.DTOs;

namespace SistemaReservas.Services.Interfaces;

public interface IAlojamientoService
{
    Task<IEnumerable<AlojamientoFormDto>> GetBySedeAsync(int sedeId);
    Task<AlojamientoFormDto?> GetByIdAsync(int id);
    Task<AlojamientoFormDto> CrearAsync(AlojamientoFormDto dto);
    Task<AlojamientoFormDto> ActualizarAsync(AlojamientoFormDto dto);
    Task EliminarAsync(int id);
}
