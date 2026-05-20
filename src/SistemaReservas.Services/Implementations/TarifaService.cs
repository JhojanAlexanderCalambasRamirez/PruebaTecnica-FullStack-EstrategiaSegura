using SistemaReservas.Domain.Interfaces;
using SistemaReservas.Services.DTOs;
using SistemaReservas.Services.Interfaces;

namespace SistemaReservas.Services.Implementations;

public class TarifaService : ITarifaService
{
    private readonly IUnitOfWork _uow;
    private const decimal ValorLavanderia = 18_000m;

    public TarifaService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<TarifaDto>> GetTarifasBySedeAsync(int sedeId, DateOnly fecha, int numeroPersonas)
    {
        var tarifas = await _uow.Tarifas.GetTarifasBySedeAsync(sedeId, fecha, numeroPersonas);
        return tarifas.Select(t => new TarifaDto
        {
            AlojamientoId = t.AlojamientoId,
            NombreSede = t.Alojamiento.Sede?.Nombre ?? string.Empty,
            NumeroAlojamiento = t.Alojamiento.Numero,
            TipoTemporada = t.Temporada.Tipo,
            NombreTemporada = t.Temporada.Nombre,
            PersonasMinimas = t.PersonasMinimas,
            PersonasMaximas = t.PersonasMaximas,
            ValorNoche = t.ValorNoche,
            ValorPersonaAdicional = t.ValorPersonaAdicional
        });
    }

    public async Task<ResultadoCalculoDto> CalcularTarifaAsync(CalculoTarifaDto calculo)
    {
        var resultado = new ResultadoCalculoDto
        {
            NumeroHabitaciones = calculo.AlojamientosIds.Count,
            NumeroNoches = calculo.FechaFin.DayNumber - calculo.FechaInicio.DayNumber
        };

        foreach (var alojamientoId in calculo.AlojamientosIds)
        {
            var tarifa = await _uow.Tarifas.GetTarifaVigenteAsync(
                alojamientoId, calculo.FechaInicio, calculo.NumeroPersonas);

            if (tarifa is null) continue;

            var subtotal = tarifa.ValorNoche * resultado.NumeroNoches;
            resultado.ValorHabitaciones += subtotal;

            var personasAdicionales = Math.Max(0, calculo.NumeroPersonas - tarifa.PersonasMaximas);
            resultado.ValorPersonasAdicionales += tarifa.ValorPersonaAdicional * personasAdicionales * resultado.NumeroNoches;

            resultado.Detalles.Add(new DetalleCalculoDto
            {
                NumeroAlojamiento = alojamientoId.ToString(),
                NumeroNoches = resultado.NumeroNoches,
                ValorNoche = tarifa.ValorNoche,
                Subtotal = subtotal
            });
        }

        if (calculo.ServicioLavanderia)
            resultado.ValorLavanderia = ValorLavanderia;

        resultado.ValorTotal = resultado.ValorHabitaciones
            + resultado.ValorPersonasAdicionales
            + resultado.ValorLavanderia;

        return resultado;
    }
}
