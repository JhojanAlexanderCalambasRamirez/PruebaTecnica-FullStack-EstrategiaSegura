using SistemaReservas.Services.DTOs;

namespace SistemaReservas.Services.Interfaces;

public interface IReservaService
{
    Task<IEnumerable<ReservaDto>> GetMisReservasAsync(string userId);
    Task<IEnumerable<ReservaDto>> GetTodasReservasAsync();
    Task<ReservaDto?> GetByIdAsync(int id);
    Task<ReservaDto> CrearReservaAsync(CrearReservaDto dto);
    Task CancelarReservaAsync(int id, string userId);
    Task CancelarReservaAdminAsync(int id);
}
