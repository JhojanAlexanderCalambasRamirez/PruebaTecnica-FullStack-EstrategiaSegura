using Microsoft.EntityFrameworkCore;
using SistemaReservas.Data.Context;
using SistemaReservas.Domain.Entities;
using SistemaReservas.Domain.Interfaces;

namespace SistemaReservas.Data.Repositories;

public class AlojamientoRepository : Repository<Alojamiento>, IAlojamientoRepository
{
    public AlojamientoRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Alojamiento>> GetBySedeAsync(int sedeId) =>
        await _dbSet.Where(a => a.SedeId == sedeId && a.Activo).ToListAsync();

    public async Task<IEnumerable<Alojamiento>> GetDisponiblesAsync(
        int sedeId, DateOnly fechaInicio, DateOnly fechaFin)
    {
        var d1 = fechaInicio.ToDateTime(TimeOnly.MinValue);
        var d2 = fechaFin.ToDateTime(TimeOnly.MinValue);
        return await _dbSet
            .FromSqlInterpolated($"EXEC sp_HabitacionesDisponiblesFechas {sedeId}, {d1}, {d2}")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Alojamiento>> GetDisponiblesPorPersonasAsync(
        int sedeId, DateOnly fechaInicio, DateOnly fechaFin, int numeroPersonas)
    {
        var d1 = fechaInicio.ToDateTime(TimeOnly.MinValue);
        var d2 = fechaFin.ToDateTime(TimeOnly.MinValue);
        return await _dbSet
            .FromSqlInterpolated($"EXEC sp_HabitacionesDisponiblesPersonas {sedeId}, {d1}, {d2}, {numeroPersonas}")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Alojamiento?> GetWithHabitacionesAsync(int alojamientoId) =>
        await _dbSet
            .Include(a => a.Habitaciones)
            .Include(a => a.Tarifas)
                .ThenInclude(t => t.Temporada)
            .FirstOrDefaultAsync(a => a.Id == alojamientoId);
}
