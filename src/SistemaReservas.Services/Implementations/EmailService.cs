using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using SistemaReservas.Services.DTOs;
using SistemaReservas.Services.Interfaces;

namespace SistemaReservas.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config) => _config = config;

    public async Task EnviarAsync(EmailDto email)
    {
        var remitente = _config["Email:De"] ?? throw new InvalidOperationException("Email:De no configurado.");
        var host = _config["Email:Host"] ?? throw new InvalidOperationException("Email:Host no configurado.");
        var usuario = _config["Email:Usuario"] ?? throw new InvalidOperationException("Email:Usuario no configurado.");
        var clave = _config["Email:Clave"] ?? throw new InvalidOperationException("Email:Clave no configurado.");
        var puerto = int.Parse(_config["Email:Puerto"] ?? "587");

        var mensaje = new MimeMessage();
        mensaje.From.Add(MailboxAddress.Parse(remitente));
        mensaje.To.Add(MailboxAddress.Parse(email.Para));
        mensaje.Subject = email.Asunto;

        var bodyBuilder = new BodyBuilder();
        if (email.EsHtml)
            bodyBuilder.HtmlBody = email.Cuerpo;
        else
            bodyBuilder.TextBody = email.Cuerpo;

        mensaje.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(host, puerto, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(usuario, clave);
        await smtp.SendAsync(mensaje);
        await smtp.DisconnectAsync(true);
    }

    public async Task EnviarRecuperacionContrasenaAsync(string correo, string nombreCompleto, string enlace)
    {
        var cuerpo = $"""
            <h2>Recuperacion de Contrasena - Sistema de Reservas</h2>
            <p>Hola <strong>{nombreCompleto}</strong>,</p>
            <p>Hemos recibido una solicitud para restablecer tu contrasena.</p>
            <p>Haz clic en el siguiente enlace para continuar:</p>
            <p><a href="{enlace}">Restablecer contrasena</a></p>
            <p>Si no solicitaste este cambio, ignora este correo.</p>
            """;

        await EnviarAsync(new EmailDto
        {
            Para = correo,
            Asunto = "Recuperacion de contrasena - Sistema de Reservas",
            Cuerpo = cuerpo
        });
    }
}
