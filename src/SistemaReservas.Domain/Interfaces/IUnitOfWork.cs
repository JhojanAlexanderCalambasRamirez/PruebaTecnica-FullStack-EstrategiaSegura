namespace SistemaReservas.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ISedeRepository Sedes { get; }
    IAlojamientoRepository Alojamientos { get; }
    IReservaRepository Reservas { get; }
    ITarifaRepository Tarifas { get; }

    Task<int> CommitAsync();
}
