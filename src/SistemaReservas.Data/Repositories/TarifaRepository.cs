using Microsoft.EntityFrameworkCore;
using SistemaReservas.Data.Context;
using SistemaReservas.Domain.Entities;
using SistemaReservas.Domain.Interfaces;

namespace SistemaReservas.Data.Repositories;

public class TarifaRepository : Repository<Tarifa>, ITarifaRepository
{
    public TarifaRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Tarifa>> GetByAlojamientoAsync(int alojamientoId) =>
        await _dbSet
            .Include(t => t.Temporada)
            .Where(t => t.AlojamientoId == alojamientoId)
            .ToListAsync();

    public async Task<Tarifa?> GetTarifaVigenteAsync(int alojamientoId, DateOnly fecha, int numeroPersonas) =>
        await _dbSet
            .Include(t => t.Temporada)
            .Where(t => t.AlojamientoId == alojamientoId
                && t.Temporada.FechaInicio <= fecha
                && t.Temporada.FechaFin >= fecha
                && t.PersonasMinimas <= numeroPersonas
                && t.PersonasMaximas >= numeroPersonas)
            .FirstOrDefaultAsync();

    public async Task<Tarifa?> GetTarifaOrdinarioAsync(int alojamientoId, DateOnly fecha, int numeroPersonas) =>
        await _dbSet
            .Include(t => t.Temporada)
            .Where(t => t.AlojamientoId == alojamientoId
                && t.Temporada.FechaInicio <= fecha
                && t.Temporada.FechaFin >= fecha
                && t.Temporada.Tipo != Domain.Enums.TipoTemporada.EspecialLunesJueves
                && t.PersonasMinimas <= numeroPersonas
                && t.PersonasMaximas >= numeroPersonas)
            .FirstOrDefaultAsync();

    public async Task<Tarifa?> GetTarifaEspecialAsync(int alojamientoId, int numeroPersonas) =>
        await _dbSet
            .Include(t => t.Temporada)
            .Where(t => t.AlojamientoId == alojamientoId
                && t.Temporada.Tipo == Domain.Enums.TipoTemporada.EspecialLunesJueves
                && t.PersonasMinimas <= numeroPersonas
                && t.PersonasMaximas >= numeroPersonas)
            .FirstOrDefaultAsync();

    public async Task<IEnumerable<Tarifa>> GetTarifasBySedeAsync(int sedeId, DateOnly fecha, int numeroPersonas) =>
        await _dbSet
            .Include(t => t.Temporada)
            .Include(t => t.Alojamiento)
            .Where(t => t.Alojamiento.SedeId == sedeId
                && t.Temporada.FechaInicio <= fecha
                && t.Temporada.FechaFin >= fecha
                && t.PersonasMinimas <= numeroPersonas
                && t.PersonasMaximas >= numeroPersonas)
            .ToListAsync();
}
