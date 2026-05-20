using Microsoft.EntityFrameworkCore;
using SistemaReservas.Data.Context;
using SistemaReservas.Domain.Entities;
using SistemaReservas.Domain.Enums;
using SistemaReservas.Domain.Interfaces;

namespace SistemaReservas.Data.Repositories;

public class SedeRepository : Repository<Sede>, ISedeRepository
{
    public SedeRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Sede>> GetSedesActivasAsync() =>
        await _dbSet.Where(s => s.Activa).OrderBy(s => s.Nombre).ToListAsync();

    public async Task<IEnumerable<Sede>> GetSedesByTipoAsync(TipoSede tipo) =>
        await _dbSet.Where(s => s.Tipo == tipo && s.Activa).ToListAsync();

    public async Task<Sede?> GetSedeWithAlojamientosAsync(int sedeId) =>
        await _dbSet
            .Include(s => s.Alojamientos.Where(a => a.Activo))
                .ThenInclude(a => a.Habitaciones)
            .FirstOrDefaultAsync(s => s.Id == sedeId);
}
