using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SistemaReservas.Data.Identity;
using SistemaReservas.Services.Interfaces;
using SistemaReservas.Web.ViewModels;

namespace SistemaReservas.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IEmailService _emailService;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IEmailService emailService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailService = emailService;
    }

    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost] [AllowAnonymous] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _userManager.FindByNameAsync(vm.NumeroDocumento);
        if (user is null)
        {
            ModelState.AddModelError("", "Documento o clave incorrectos.");
            return View(vm);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user, vm.Clave, vm.Recordar, lockoutOnFailure: true);

        if (result.Succeeded)
            return LocalRedirect(returnUrl ?? Url.Action("Index", "Home")!);

        if (result.IsLockedOut)
            ModelState.AddModelError("", "Cuenta bloqueada temporalmente.");
        else
            ModelState.AddModelError("", "Documento o clave incorrectos.");

        return View(vm);
    }

    [AllowAnonymous]
    public IActionResult Register() => View();

    [HttpPost] [AllowAnonymous] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = new ApplicationUser
        {
            UserName = vm.NumeroDocumento,
            Email = vm.Email,
            NombreCompleto = vm.NombreCompleto,
            NumeroDocumento = vm.NumeroDocumento,
            FechaNacimiento = vm.FechaNacimiento,
            Celular = vm.Celular,
            Departamento = vm.Departamento,
            Municipio = vm.Municipio,
            Barrio = vm.Barrio,
            DireccionResidencia = vm.DireccionResidencia,
            TelefonoResidencia = vm.TelefonoResidencia,
            PreguntaSecreta = vm.PreguntaSecreta,
            RespuestaSecreta = vm.RespuestaSecreta,
            AutorizaCorreo = vm.AutorizaCorreo,
            AutorizaCelular = vm.AutorizaCelular
        };

        var result = await _userManager.CreateAsync(user, vm.Clave);

        if (result.Succeeded)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(vm);
    }

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult ForgotPassword() => View();

    [HttpPost] [AllowAnonymous] [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(string email)
    {
        if (string.IsNullOrEmpty(email)) return View();

        var user = await _userManager.FindByEmailAsync(email);
        if (user is not null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var callbackUrl = Url.Action("ResetPassword", "Account",
                new { userId = user.Id, token }, Request.Scheme)!;

            await _emailService.EnviarRecuperacionContrasenaAsync(
                user.Email!, user.NombreCompleto, callbackUrl);
        }

        TempData["Mensaje"] = "Si el correo está registrado, recibirás las instrucciones.";
        return View();
    }

    [Authorize]
    public async Task<IActionResult> ActualizarDatos()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        var vm = new RegisterViewModel
        {
            NumeroDocumento = user.NumeroDocumento,
            NombreCompleto = user.NombreCompleto,
            FechaNacimiento = user.FechaNacimiento,
            Celular = user.Celular,
            Email = user.Email ?? string.Empty,
            Departamento = user.Departamento,
            Municipio = user.Municipio,
            Barrio = user.Barrio,
            DireccionResidencia = user.DireccionResidencia,
            TelefonoResidencia = user.TelefonoResidencia,
            AutorizaCorreo = user.AutorizaCorreo,
            AutorizaCelular = user.AutorizaCelular
        };
        return View(vm);
    }

    [HttpPost] [Authorize] [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActualizarDatos(RegisterViewModel vm)
    {
        // Solo validar campos que no incluyen clave (actualizar datos no cambia clave)
        ModelState.Remove(nameof(vm.Clave));
        ModelState.Remove(nameof(vm.ConfirmarClave));

        if (!ModelState.IsValid) return View(vm);

        var user = await _userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        user.NombreCompleto = vm.NombreCompleto;
        user.FechaNacimiento = vm.FechaNacimiento;
        user.Celular = vm.Celular;
        user.Email = vm.Email;
        user.Departamento = vm.Departamento;
        user.Municipio = vm.Municipio;
        user.Barrio = vm.Barrio;
        user.DireccionResidencia = vm.DireccionResidencia;
        user.TelefonoResidencia = vm.TelefonoResidencia;
        user.AutorizaCorreo = vm.AutorizaCorreo;
        user.AutorizaCelular = vm.AutorizaCelular;

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
        {
            TempData["Exito"] = "Datos actualizados correctamente.";
            return RedirectToAction(nameof(ActualizarDatos));
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(vm);
    }

    [AllowAnonymous]
    public IActionResult ResetPassword(string userId, string token) =>
        View(new ResetPasswordViewModel { UserId = userId, Token = token });

    [HttpPost] [AllowAnonymous] [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _userManager.FindByIdAsync(vm.UserId);
        if (user is null) return RedirectToAction(nameof(Login));

        var result = await _userManager.ResetPasswordAsync(user, vm.Token, vm.NuevaClave);

        if (result.Succeeded)
        {
            TempData["Exito"] = "Contraseña restablecida exitosamente.";
            return RedirectToAction(nameof(Login));
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(vm);
    }
}
