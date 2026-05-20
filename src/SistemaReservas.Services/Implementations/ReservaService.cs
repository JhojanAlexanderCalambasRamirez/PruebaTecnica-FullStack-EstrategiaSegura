using SistemaReservas.Domain.Entities;
using SistemaReservas.Domain.Enums;
using SistemaReservas.Domain.Interfaces;
using SistemaReservas.Services.DTOs;
using SistemaReservas.Services.Interfaces;

namespace SistemaReservas.Services.Implementations;

public class ReservaService : IReservaService
{
    private readonly IUnitOfWork _uow;
    private readonly ITarifaService _tarifaService;

    public ReservaService(IUnitOfWork uow, ITarifaService tarifaService)
    {
        _uow = uow;
        _tarifaService = tarifaService;
    }

    public async Task<IEnumerable<ReservaDto>> GetMisReservasAsync(string userId)
    {
        var reservas = await _uow.Reservas.GetByUserAsync(userId);
        return reservas.Select(MapToDto);
    }

    public async Task<IEnumerable<ReservaDto>> GetTodasReservasAsync()
    {
        var reservas = await _uow.Reservas.GetTodasAsync();
        return reservas.Select(MapToDto);
    }

    public async Task<ReservaDto?> GetByIdAsync(int id)
    {
        var reserva = await _uow.Reservas.GetWithDetallesAsync(id);
        return reserva is null ? null : MapToDto(reserva);
    }

    public async Task<ReservaDto> CrearReservaAsync(CrearReservaDto dto)
    {
        foreach (var alojamientoId in dto.AlojamientosIds)
        {
            var conflicto = await _uow.Reservas.ExisteConflictoAsync(
                alojamientoId, dto.FechaLlegada, dto.FechaSalida);

            if (conflicto)
                throw new InvalidOperationException(
                    $"El alojamiento {alojamientoId} no está disponible en las fechas seleccionadas.");
        }

        var calculo = await _tarifaService.CalcularTarifaAsync(new CalculoTarifaDto
        {
            SedeId = dto.SedeId,
            AlojamientosIds = dto.AlojamientosIds,
            FechaInicio = dto.FechaLlegada,
            FechaFin = dto.FechaSalida,
            NumeroPersonas = dto.NumeroPersonas,
            ServicioLavanderia = dto.ServicioLavanderia
        });

        var reserva = new Reserva
        {
            UserId = dto.UserId,
            SedeId = dto.SedeId,
            FechaReserva = DateTime.UtcNow,
            FechaLlegada = dto.FechaLlegada,
            FechaSalida = dto.FechaSalida,
            NumeroPersonas = dto.NumeroPersonas,
            ServicioLavanderia = dto.ServicioLavanderia,
            ValorTotal = calculo.ValorTotal,
            Observaciones = dto.Observaciones,
            Estado = EstadoReserva.Confirmada
        };

        foreach (var detalle in calculo.Detalles)
        {
            reserva.Detalles.Add(new DetalleReserva
            {
                AlojamientoId = int.Parse(detalle.NumeroAlojamiento),
                ValorNoche = detalle.ValorNoche,
                NumeroNoches = detalle.NumeroNoches,
                Subtotal = detalle.Subtotal
            });
        }

        await _uow.Reservas.AddAsync(reserva);
        await _uow.CommitAsync();

        return MapToDto(reserva);
    }

    public async Task CancelarReservaAsync(int id, string userId)
    {
        var reserva = await _uow.Reservas.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Reserva {id} no encontrada.");

        if (reserva.UserId != userId)
            throw new UnauthorizedAccessException("No tiene permiso para cancelar esta reserva.");

        reserva.Estado = EstadoReserva.Cancelada;
        _uow.Reservas.Update(reserva);
        await _uow.CommitAsync();
    }

    public async Task CancelarReservaAdminAsync(int id)
    {
        var reserva = await _uow.Reservas.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Reserva {id} no encontrada.");

        reserva.Estado = EstadoReserva.Cancelada;
        _uow.Reservas.Update(reserva);
        await _uow.CommitAsync();
    }

    private static ReservaDto MapToDto(Reserva r) => new()
    {
        Id = r.Id,
        UserId = r.UserId,
        NombreSede = r.Sede?.Nombre ?? string.Empty,
        FechaReserva = r.FechaReserva,
        FechaLlegada = r.FechaLlegada,
        FechaSalida = r.FechaSalida,
        NumeroPersonas = r.NumeroPersonas,
        NumeroHabitaciones = r.Detalles.Count,
        ValorTotal = r.ValorTotal,
        Estado = r.Estado,
        Detalles = r.Detalles.Select(d => new DetalleReservaDto
        {
            NumeroAlojamiento = d.Alojamiento?.Numero ?? d.AlojamientoId.ToString(),
            ValorNoche = d.ValorNoche,
            NumeroNoches = d.NumeroNoches,
            Subtotal = d.Subtotal
        }).ToList()
    };
}
