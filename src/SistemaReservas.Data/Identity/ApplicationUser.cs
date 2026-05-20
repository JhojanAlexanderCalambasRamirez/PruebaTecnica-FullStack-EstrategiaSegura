using Microsoft.AspNetCore.Identity;

namespace SistemaReservas.Data.Identity;

public class ApplicationUser : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public DateOnly FechaNacimiento { get; set; }
    public string? Celular { get; set; }
    public string Departamento { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public string Barrio { get; set; } = string.Empty;
    public string DireccionResidencia { get; set; } = string.Empty;
    public string? TelefonoResidencia { get; set; }
    public string? PreguntaSecreta { get; set; }
    public string? RespuestaSecreta { get; set; }
    public bool AutorizaCorreo { get; set; } = true;
    public bool AutorizaCelular { get; set; } = true;
}
