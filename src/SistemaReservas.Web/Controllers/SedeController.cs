using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaReservas.Services.DTOs;
using SistemaReservas.Services.Interfaces;

namespace SistemaReservas.Web.Controllers;

[Authorize]
public class SedeController : Controller
{
    private readonly ISedeService _sedeService;

    public SedeController(ISedeService sedeService) => _sedeService = sedeService;

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var sedes = await _sedeService.GetTodasAsync();
        return View(sedes);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var sede = await _sedeService.GetByIdAsync(id);
        if (sede is null) return NotFound();
        return View(sede);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new SedeDto());

    [HttpPost] [ValidateAntiForgeryToken] [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(SedeDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _sedeService.CrearAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var sede = await _sedeService.GetByIdAsync(id);
        if (sede is null) return NotFound();
        return View(sede);
    }

    [HttpPost] [ValidateAntiForgeryToken] [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(SedeDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _sedeService.ActualizarAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost] [ValidateAntiForgeryToken] [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _sedeService.EliminarAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
