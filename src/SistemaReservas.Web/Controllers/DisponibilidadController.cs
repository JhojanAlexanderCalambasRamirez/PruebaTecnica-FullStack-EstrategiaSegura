using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaReservas.Services.DTOs;
using SistemaReservas.Services.Interfaces;
using SistemaReservas.Web.ViewModels;

namespace SistemaReservas.Web.Controllers;

[Authorize]
public class DisponibilidadController : Controller
{
    private readonly IDisponibilidadService _disponibilidadService;
    private readonly ISedeService _sedeService;

    public DisponibilidadController(
        IDisponibilidadService disponibilidadService,
        ISedeService sedeService)
    {
        _disponibilidadService = disponibilidadService;
        _sedeService = sedeService;
    }

    public async Task<IActionResult> Index(int sedeId)
    {
        var sede = await _sedeService.GetByIdAsync(sedeId);
        if (sede is null) return NotFound();

        return View(new DisponibilidadViewModel { SedeId = sedeId });
    }

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Consultar(DisponibilidadViewModel vm)
    {
        if (!ModelState.IsValid) return View("Index", vm);

        var resultado = await _disponibilidadService.ConsultarDisponibilidadAsync(new DisponibilidadRequestDto
        {
            SedeId = vm.SedeId,
            FechaInicio = vm.FechaLlegada,
            FechaFin = vm.FechaSalida,
            NumeroPersonas = vm.NumeroPersonas
        });

        vm.Resultado = resultado;
        return View("Index", vm);
    }
}
