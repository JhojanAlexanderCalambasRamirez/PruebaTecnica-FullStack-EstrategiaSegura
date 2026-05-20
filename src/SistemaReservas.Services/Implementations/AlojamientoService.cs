using SistemaReservas.Domain.Entities;
using SistemaReservas.Domain.Interfaces;
using SistemaReservas.Services.DTOs;
using SistemaReservas.Services.Interfaces;

namespace SistemaReservas.Services.Implementations;

public class AlojamientoService : IAlojamientoService
{
    private readonly IUnitOfWork _uow;

    public AlojamientoService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<AlojamientoFormDto>> GetBySedeAsync(int sedeId)
    {
        var sede = await _uow.Sedes.GetByIdAsync(sedeId);
        var alojamientos = await _uow.Alojamientos.GetBySedeAsync(sedeId);
        var nombreSede = sede?.Nombre ?? string.Empty;
        return alojamientos.Select(a => MapToDto(a, nombreSede));
    }

    public async Task<AlojamientoFormDto?> GetByIdAsync(int id)
    {
        var alojamiento = await _uow.Alojamientos.GetByIdAsync(id);
        if (alojamiento is null) return null;
        var sede = await _uow.Sedes.GetByIdAsync(alojamiento.SedeId);
        return MapToDto(alojamiento, sede?.Nombre ?? string.Empty);
    }

    public async Task<AlojamientoFormDto> CrearAsync(AlojamientoFormDto dto)
    {
        var alojamiento = MapToEntity(dto);
        await _uow.Alojamientos.AddAsync(alojamiento);
        await _uow.CommitAsync();
        return MapToDto(alojamiento, dto.NombreSede);
    }

    public async Task<AlojamientoFormDto> ActualizarAsync(AlojamientoFormDto dto)
    {
        var alojamiento = await _uow.Alojamientos.GetByIdAsync(dto.Id)
            ?? throw new KeyNotFoundException($"Alojamiento {dto.Id} no encontrado.");

        alojamiento.Numero             = dto.Numero;
        alojamiento.Descripcion        = dto.Descripcion;
        alojamiento.Tipo               = dto.Tipo;
        alojamiento.CapacidadMaxima    = dto.CapacidadMaxima;
        alojamiento.TieneCocineta      = dto.TieneCocineta;
        alojamiento.TieneBano          = dto.TieneBano;
        alojamiento.TieneTelevision    = dto.TieneTelevision;
        alojamiento.TieneNevera        = dto.TieneNevera;
        alojamiento.TieneTerrazaComedor = dto.TieneTerrazaComedor;
        alojamiento.Activo             = dto.Activo;

        _uow.Alojamientos.Update(alojamiento);
        await _uow.CommitAsync();
        return MapToDto(alojamiento, dto.NombreSede);
    }

    public async Task EliminarAsync(int id)
    {
        var alojamiento = await _uow.Alojamientos.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Alojamiento {id} no encontrado.");
        alojamiento.Activo = false;
        _uow.Alojamientos.Update(alojamiento);
        await _uow.CommitAsync();
    }

    private static AlojamientoFormDto MapToDto(Alojamiento a, string nombreSede) => new()
    {
        Id                  = a.Id,
        SedeId              = a.SedeId,
        NombreSede          = nombreSede,
        Numero              = a.Numero,
        Descripcion         = a.Descripcion,
        Tipo                = a.Tipo,
        CapacidadMaxima     = a.CapacidadMaxima,
        TieneCocineta       = a.TieneCocineta,
        TieneBano           = a.TieneBano,
        TieneTelevision     = a.TieneTelevision,
        TieneNevera         = a.TieneNevera,
        TieneTerrazaComedor = a.TieneTerrazaComedor,
        Activo              = a.Activo
    };

    private static Alojamiento MapToEntity(AlojamientoFormDto dto) => new()
    {
        SedeId              = dto.SedeId,
        Numero              = dto.Numero,
        Descripcion         = dto.Descripcion,
        Tipo                = dto.Tipo,
        CapacidadMaxima     = dto.CapacidadMaxima,
        TieneCocineta       = dto.TieneCocineta,
        TieneBano           = dto.TieneBano,
        TieneTelevision     = dto.TieneTelevision,
        TieneNevera         = dto.TieneNevera,
        TieneTerrazaComedor = dto.TieneTerrazaComedor,
        Activo              = dto.Activo
    };
}
