using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaReservas.Services.DTOs;
using SistemaReservas.Services.Interfaces;

namespace SistemaReservas.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AlojamientoController : Controller
{
    private readonly IAlojamientoService _alojamientoService;

    public AlojamientoController(IAlojamientoService alojamientoService)
        => _alojamientoService = alojamientoService;

    public async Task<IActionResult> Details(int id)
    {
        var dto = await _alojamientoService.GetByIdAsync(id);
        if (dto is null) return NotFound();
        return View(dto);
    }

    public IActionResult Create(int sedeId, string nombreSede)
        => View(new AlojamientoFormDto { SedeId = sedeId, NombreSede = nombreSede, Activo = true });

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AlojamientoFormDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _alojamientoService.CrearAsync(dto);
            TempData["Exito"] = $"Alojamiento {dto.Numero} creado correctamente.";
            return RedirectToAction("Details", "Sede", new { id = dto.SedeId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var dto = await _alojamientoService.GetByIdAsync(id);
        if (dto is null) return NotFound();
        return View(dto);
    }

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AlojamientoFormDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _alojamientoService.ActualizarAsync(dto);
            TempData["Exito"] = $"Alojamiento {dto.Numero} actualizado correctamente.";
            return RedirectToAction("Details", "Sede", new { id = dto.SedeId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int sedeId)
    {
        await _alojamientoService.EliminarAsync(id);
        TempData["Exito"] = "Alojamiento desactivado correctamente.";
        return RedirectToAction("Details", "Sede", new { id = sedeId });
    }
}
