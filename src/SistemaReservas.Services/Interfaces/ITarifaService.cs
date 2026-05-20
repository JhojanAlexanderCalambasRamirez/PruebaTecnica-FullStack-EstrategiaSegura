using SistemaReservas.Services.DTOs;

namespace SistemaReservas.Services.Interfaces;

public interface ITarifaService
{
    Task<IEnumerable<TarifaDto>> GetTarifasBySedeAsync(int sedeId, DateOnly fecha, int numeroPersonas);
    Task<ResultadoCalculoDto> CalcularTarifaAsync(CalculoTarifaDto calculo);
}
