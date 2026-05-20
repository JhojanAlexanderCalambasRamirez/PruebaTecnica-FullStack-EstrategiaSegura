using SistemaReservas.Data.Context;
using SistemaReservas.Data.Repositories;
using SistemaReservas.Domain.Interfaces;

namespace SistemaReservas.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public ISedeRepository Sedes { get; }
    public IAlojamientoRepository Alojamientos { get; }
    public IReservaRepository Reservas { get; }
    public ITarifaRepository Tarifas { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Sedes = new SedeRepository(context);
        Alojamientos = new AlojamientoRepository(context);
        Reservas = new ReservaRepository(context);
        Tarifas = new TarifaRepository(context);
    }

    public async Task<int> CommitAsync() =>
        await _context.SaveChangesAsync();

    public void Dispose() =>
        _context.Dispose();
}
