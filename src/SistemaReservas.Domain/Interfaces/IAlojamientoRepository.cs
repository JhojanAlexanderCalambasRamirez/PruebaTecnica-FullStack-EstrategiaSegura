using SistemaReservas.Domain.Entities;

namespace SistemaReservas.Domain.Interfaces;

public interface IAlojamientoRepository : IRepository<Alojamiento>
{
    Task<IEnumerable<Alojamiento>> GetBySedeAsync(int sedeId);
    Task<IEnumerable<Alojamiento>> GetDisponiblesAsync(int sedeId, DateOnly fechaInicio, DateOnly fechaFin);
    Task<IEnumerable<Alojamiento>> GetDisponiblesPorPersonasAsync(int sedeId, DateOnly fechaInicio, DateOnly fechaFin, int numeroPersonas);
    Task<Alojamiento?> GetWithHabitacionesAsync(int alojamientoId);
}
