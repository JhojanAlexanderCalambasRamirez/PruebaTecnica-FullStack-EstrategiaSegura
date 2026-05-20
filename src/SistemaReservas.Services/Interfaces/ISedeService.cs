using SistemaReservas.Services.DTOs;

namespace SistemaReservas.Services.Interfaces;

public interface ISedeService
{
    Task<IEnumerable<SedeDto>> GetTodasAsync();
    Task<SedeDto?> GetByIdAsync(int id);
    Task<SedeDto> CrearAsync(SedeDto dto);
    Task<SedeDto> ActualizarAsync(SedeDto dto);
    Task EliminarAsync(int id);
}
