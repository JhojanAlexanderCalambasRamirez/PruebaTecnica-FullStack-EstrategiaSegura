using SistemaReservas.Domain.Entities;
using SistemaReservas.Domain.Interfaces;
using SistemaReservas.Services.DTOs;
using SistemaReservas.Services.Interfaces;

namespace SistemaReservas.Services.Implementations;

public class SedeService : ISedeService
{
    private readonly IUnitOfWork _uow;

    public SedeService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<SedeDto>> GetTodasAsync()
    {
        var sedes = await _uow.Sedes.GetSedesActivasAsync();
        return sedes.Select(MapToDto);
    }

    public async Task<SedeDto?> GetByIdAsync(int id)
    {
        var sede = await _uow.Sedes.GetSedeWithAlojamientosAsync(id);
        return sede is null ? null : MapToDto(sede);
    }

    public async Task<SedeDto> CrearAsync(SedeDto dto)
    {
        var sede = MapToEntity(dto);
        await _uow.Sedes.AddAsync(sede);
        await _uow.CommitAsync();
        return MapToDto(sede);
    }

    public async Task<SedeDto> ActualizarAsync(SedeDto dto)
    {
        var sede = await _uow.Sedes.GetByIdAsync(dto.Id)
            ?? throw new KeyNotFoundException($"Sede {dto.Id} no encontrada.");
        sede.Nombre = dto.Nombre;
        sede.Descripcion = dto.Descripcion;
        sede.Ubicacion = dto.Ubicacion;
        sede.Tipo = dto.Tipo;
        sede.CapacidadMaxima = dto.CapacidadMaxima;
        sede.ImagenUrl = dto.ImagenUrl;
        _uow.Sedes.Update(sede);
        await _uow.CommitAsync();
        return MapToDto(sede);
    }

    public async Task EliminarAsync(int id)
    {
        var sede = await _uow.Sedes.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Sede {id} no encontrada.");
        sede.Activa = false;
        _uow.Sedes.Update(sede);
        await _uow.CommitAsync();
    }

    private static SedeDto MapToDto(Sede s) => new()
    {
        Id = s.Id,
        Nombre = s.Nombre,
        Descripcion = s.Descripcion,
        Ubicacion = s.Ubicacion,
        Tipo = s.Tipo,
        CapacidadMaxima = s.CapacidadMaxima,
        ImagenUrl = s.ImagenUrl
    };

    private static Sede MapToEntity(SedeDto dto) => new()
    {
        Nombre = dto.Nombre,
        Descripcion = dto.Descripcion,
        Ubicacion = dto.Ubicacion,
        Tipo = dto.Tipo,
        CapacidadMaxima = dto.CapacidadMaxima,
        ImagenUrl = dto.ImagenUrl
    };
}
