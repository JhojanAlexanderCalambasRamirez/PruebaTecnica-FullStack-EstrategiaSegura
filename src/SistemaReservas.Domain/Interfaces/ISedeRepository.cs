using SistemaReservas.Domain.Entities;
using SistemaReservas.Domain.Enums;

namespace SistemaReservas.Domain.Interfaces;

public interface ISedeRepository : IRepository<Sede>
{
    Task<IEnumerable<Sede>> GetSedesActivasAsync();
    Task<IEnumerable<Sede>> GetSedesByTipoAsync(TipoSede tipo);
    Task<Sede?> GetSedeWithAlojamientosAsync(int sedeId);
}
