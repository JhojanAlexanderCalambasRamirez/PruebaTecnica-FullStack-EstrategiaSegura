using SistemaReservas.Services.DTOs;

namespace SistemaReservas.Services.Interfaces;

public interface IDisponibilidadService
{
    Task<DisponibilidadResultDto> ConsultarDisponibilidadAsync(DisponibilidadRequestDto request);
}
