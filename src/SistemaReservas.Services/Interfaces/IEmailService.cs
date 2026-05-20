using SistemaReservas.Services.DTOs;

namespace SistemaReservas.Services.Interfaces;

public interface IEmailService
{
    Task EnviarAsync(EmailDto email);
    Task EnviarRecuperacionContrasenaAsync(string correo, string nombreCompleto, string token);
}
