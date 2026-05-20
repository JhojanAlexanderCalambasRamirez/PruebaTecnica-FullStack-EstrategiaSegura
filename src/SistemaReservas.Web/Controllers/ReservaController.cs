using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SistemaReservas.Data.Identity;
using SistemaReservas.Services.DTOs;
using SistemaReservas.Services.Interfaces;
using SistemaReservas.Web.ViewModels;

namespace SistemaReservas.Web.Controllers;

[Authorize]
public class ReservaController : Controller
{
    private readonly IReservaService _reservaService;
    private readonly ITarifaService _tarifaService;
    private readonly IDisponibilidadService _disponibilidadService;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReservaController(
        IReservaService reservaService,
        ITarifaService tarifaService,
        IDisponibilidadService disponibilidadService,
        UserManager<ApplicationUser> userManager)
    {
        _reservaService = reservaService;
        _tarifaService = tarifaService;
        _disponibilidadService = disponibilidadService;
        _userManager = userManager;
    }

    public async Task<IActionResult> MisReservas()
    {
        var userId = _userManager.GetUserId(User)!;
        var reservas = await _reservaService.GetMisReservasAsync(userId);
        return View(reservas);
    }

    public async Task<IActionResult> Crear(int sedeId, string fechaLlegada, string fechaSalida, int personas)
    {
        var llegada = DateOnly.Parse(fechaLlegada);
        var salida = DateOnly.Parse(fechaSalida);

        var disponibilidad = await _disponibilidadService.ConsultarDisponibilidadAsync(new DisponibilidadRequestDto
        {
            SedeId = sedeId,
            FechaInicio = llegada,
            FechaFin = salida,
            NumeroPersonas = personas
        });

        ViewBag.Alojamientos = disponibilidad.Alojamientos;

        var vm = new CrearReservaViewModel
        {
            SedeId = sedeId,
            NombreSede = disponibilidad.Sede.Nombre,
            FechaLlegada = llegada,
            FechaSalida = salida,
            NumeroPersonas = personas
        };
        return View(vm);
    }

    private async Task PopulaViewBagAlojamientos(CrearReservaViewModel vm)
    {
        var disponibilidad = await _disponibilidadService.ConsultarDisponibilidadAsync(new DisponibilidadRequestDto
        {
            SedeId = vm.SedeId,
            FechaInicio = vm.FechaLlegada,
            FechaFin = vm.FechaSalida,
            NumeroPersonas = vm.NumeroPersonas
        });
        ViewBag.Alojamientos = disponibilidad.Alojamientos;
        if (string.IsNullOrEmpty(vm.NombreSede))
            vm.NombreSede = disponibilidad.Sede.Nombre;
    }

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Calcular(CrearReservaViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await PopulaViewBagAlojamientos(vm);
            return View("Crear", vm);
        }

        vm.Calculo = await _tarifaService.CalcularTarifaAsync(new CalculoTarifaDto
        {
            SedeId = vm.SedeId,
            AlojamientosIds = vm.AlojamientosSeleccionados,
            FechaInicio = vm.FechaLlegada,
            FechaFin = vm.FechaSalida,
            NumeroPersonas = vm.NumeroPersonas,
            ServicioLavanderia = vm.ServicioLavanderia
        });

        await PopulaViewBagAlojamientos(vm);
        return View("Crear", vm);
    }

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(CrearReservaViewModel vm)
    {
        if (!ModelState.IsValid || vm.AlojamientosSeleccionados.Count == 0)
        {
            ModelState.AddModelError("", "Debe seleccionar al menos un alojamiento.");
            await PopulaViewBagAlojamientos(vm);
            return View("Crear", vm);
        }

        var userId = _userManager.GetUserId(User)!;

        try
        {
            var reserva = await _reservaService.CrearReservaAsync(new CrearReservaDto
            {
                UserId = userId,
                SedeId = vm.SedeId,
                FechaLlegada = vm.FechaLlegada,
                FechaSalida = vm.FechaSalida,
                NumeroPersonas = vm.NumeroPersonas,
                AlojamientosIds = vm.AlojamientosSeleccionados,
                ServicioLavanderia = vm.ServicioLavanderia,
                Observaciones = vm.Observaciones
            });

            TempData["Exito"] = $"Reserva #{reserva.Id} creada exitosamente.";
            return RedirectToAction(nameof(MisReservas));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("Crear", vm);
        }
    }

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        await _reservaService.CancelarReservaAsync(id, userId);
        TempData["Exito"] = "Reserva cancelada.";
        return RedirectToAction(nameof(MisReservas));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> TodasReservas()
    {
        var reservas = (await _reservaService.GetTodasReservasAsync()).ToList();

        var userIds = reservas.Select(r => r.UserId).Distinct();
        var usuarios = new Dictionary<string, string>();
        foreach (var uid in userIds)
        {
            var user = await _userManager.FindByIdAsync(uid);
            if (user is not null)
                usuarios[uid] = user.NombreCompleto;
        }

        foreach (var r in reservas)
            r.NombreUsuario = usuarios.TryGetValue(r.UserId, out var nombre) ? nombre : r.UserId;

        return View(reservas);
    }

    [HttpPost] [ValidateAntiForgeryToken] [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CancelarAdmin(int id)
    {
        await _reservaService.CancelarReservaAdminAsync(id);
        TempData["Exito"] = $"Reserva #{id} cancelada.";
        return RedirectToAction(nameof(TodasReservas));
    }

    public async Task<IActionResult> Details(int id)
    {
        var reserva = await _reservaService.GetByIdAsync(id);
        if (reserva is null) return NotFound();
        return View(reserva);
    }
}
