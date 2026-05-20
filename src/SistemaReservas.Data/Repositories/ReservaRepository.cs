using Microsoft.EntityFrameworkCore;
using SistemaReservas.Data.Context;
using SistemaReservas.Domain.Entities;
using SistemaReservas.Domain.Enums;
using SistemaReservas.Domain.Interfaces;

namespace SistemaReservas.Data.Repositories;

public class ReservaRepository : Repository<Reserva>, IReservaRepository
{
    public ReservaRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Reserva>> GetByUserAsync(string userId) =>
        await _dbSet
            .Include(r => r.Sede)
            .Include(r => r.Detalles)
                .ThenInclude(d => d.Alojamiento)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.FechaReserva)
            .ToListAsync();

    public async Task<IEnumerable<Reserva>> GetTodasAsync() =>
        await _dbSet
            .Include(r => r.Sede)
            .Include(r => r.Detalles)
                .ThenInclude(d => d.Alojamiento)
            .OrderByDescending(r => r.FechaReserva)
            .ToListAsync();

    public async Task<IEnumerable<Reserva>> GetBySedeAsync(int sedeId) =>
        await _dbSet
            .Include(r => r.Detalles)
            .Where(r => r.SedeId == sedeId && r.Estado != EstadoReserva.Cancelada)
            .ToListAsync();

    public async Task<bool> ExisteConflictoAsync(
        int alojamientoId, DateOnly fechaInicio, DateOnly fechaFin, int? excluirReservaId = null) =>
        await _context.DetallesReserva
            .AnyAsync(d => d.AlojamientoId == alojamientoId
                && (excluirReservaId == null || d.ReservaId != excluirReservaId)
                && d.Reserva.Estado != EstadoReserva.Cancelada
                && d.Reserva.FechaLlegada < fechaFin
                && d.Reserva.FechaSalida > fechaInicio);

    public async Task<Reserva?> GetWithDetallesAsync(int reservaId) =>
        await _dbSet
            .Include(r => r.Sede)
            .Include(r => r.Detalles)
                .ThenInclude(d => d.Alojamiento)
            .FirstOrDefaultAsync(r => r.Id == reservaId);
}
