using SistemaReservas.Domain.Interfaces;
using SistemaReservas.Services.DTOs;
using SistemaReservas.Services.Interfaces;

namespace SistemaReservas.Services.Implementations;

public class DisponibilidadService : IDisponibilidadService
{
    private readonly IUnitOfWork _uow;

    public DisponibilidadService(IUnitOfWork uow) => _uow = uow;

    public async Task<DisponibilidadResultDto> ConsultarDisponibilidadAsync(DisponibilidadRequestDto request)
    {
        var sede = await _uow.Sedes.GetSedeWithAlojamientosAsync(request.SedeId)
            ?? throw new KeyNotFoundException($"Sede {request.SedeId} no encontrada.");

        var todosLosAlojamientos = await _uow.Alojamientos.GetBySedeAsync(request.SedeId);

        var disponibles = await _uow.Alojamientos.GetDisponiblesPorPersonasAsync(
            request.SedeId, request.FechaInicio, request.FechaFin, request.NumeroPersonas);

        var disponiblesIds = disponibles.Select(a => a.Id).ToHashSet();

        var detalles = new List<AlojamientoDisponibleDto>();

        foreach (var alojamiento in todosLosAlojamientos)
        {
            var tarifa = await _uow.Tarifas.GetTarifaOrdinarioAsync(
                alojamiento.Id, request.FechaInicio, request.NumeroPersonas);

            var tarifaEspecial = await _uow.Tarifas.GetTarifaEspecialAsync(
                alojamiento.Id, request.NumeroPersonas);

            detalles.Add(new AlojamientoDisponibleDto
            {
                Alojamiento = new AlojamientoDto
                {
                    Id = alojamiento.Id,
                    SedeId = alojamiento.SedeId,
                    Numero = alojamiento.Numero,
                    Descripcion = alojamiento.Descripcion,
                    Tipo = alojamiento.Tipo,
                    CapacidadMaxima = alojamiento.CapacidadMaxima
                },
                Disponible = disponiblesIds.Contains(alojamiento.Id),
                TarifaNoche = tarifa?.ValorNoche ?? 0,
                TarifaNocheEspecial = tarifaEspecial?.ValorNoche ?? 0
            });
        }

        return new DisponibilidadResultDto
        {
            Sede = new SedeDto
            {
                Id = sede.Id,
                Nombre = sede.Nombre,
                Descripcion = sede.Descripcion,
                Ubicacion = sede.Ubicacion,
                Tipo = sede.Tipo,
                CapacidadMaxima = sede.CapacidadMaxima,
                ImagenUrl = sede.ImagenUrl
            },
            Alojamientos = detalles,
            FechaInicio = request.FechaInicio,
            FechaFin = request.FechaFin,
            NumeroPersonas = request.NumeroPersonas
        };
    }
}
