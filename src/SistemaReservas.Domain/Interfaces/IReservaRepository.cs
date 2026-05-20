using SistemaReservas.Domain.Entities;

namespace SistemaReservas.Domain.Interfaces;

public interface IReservaRepository : IRepository<Reserva>
{
    Task<IEnumerable<Reserva>> GetByUserAsync(string userId);
    Task<IEnumerable<Reserva>> GetBySedeAsync(int sedeId);
    Task<IEnumerable<Reserva>> GetTodasAsync();
    Task<bool> ExisteConflictoAsync(int alojamientoId, DateOnly fechaInicio, DateOnly fechaFin, int? excluirReservaId = null);
    Task<Reserva?> GetWithDetallesAsync(int reservaId);
}
