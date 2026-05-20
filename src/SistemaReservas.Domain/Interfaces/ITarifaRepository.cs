using SistemaReservas.Domain.Entities;

namespace SistemaReservas.Domain.Interfaces;

public interface ITarifaRepository : IRepository<Tarifa>
{
    Task<IEnumerable<Tarifa>> GetByAlojamientoAsync(int alojamientoId);
    Task<Tarifa?> GetTarifaVigenteAsync(int alojamientoId, DateOnly fecha, int numeroPersonas);
    Task<Tarifa?> GetTarifaOrdinarioAsync(int alojamientoId, DateOnly fecha, int numeroPersonas);
    Task<Tarifa?> GetTarifaEspecialAsync(int alojamientoId, int numeroPersonas);
    Task<IEnumerable<Tarifa>> GetTarifasBySedeAsync(int sedeId, DateOnly fecha, int numeroPersonas);
}
