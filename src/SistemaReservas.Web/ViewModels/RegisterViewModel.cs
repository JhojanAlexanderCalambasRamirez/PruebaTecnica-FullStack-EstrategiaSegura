using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.Web.ViewModels;

public class RegisterViewModel
{
    [Required] [Display(Name = "Nro Documento")]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Required] [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required] [Display(Name = "Fecha de Nacimiento")]
    [DataType(DataType.Date)]
    public DateOnly FechaNacimiento { get; set; }

    [Display(Name = "Celular")]
    public string? Celular { get; set; }

    [Required] [EmailAddress] [Display(Name = "Dirección Email")]
    public string Email { get; set; } = string.Empty;

    [Required] [Display(Name = "Departamento")]
    public string Departamento { get; set; } = string.Empty;

    [Required] [Display(Name = "Municipio")]
    public string Municipio { get; set; } = string.Empty;

    [Required] [Display(Name = "Barrio")]
    public string Barrio { get; set; } = string.Empty;

    [Required] [Display(Name = "Dirección Residencia")]
    public string DireccionResidencia { get; set; } = string.Empty;

    [Display(Name = "Teléfono Residencia")]
    public string? TelefonoResidencia { get; set; }

    [Required] [Display(Name = "Pregunta Secreta")]
    public string PreguntaSecreta { get; set; } = string.Empty;

    [Required] [Display(Name = "Respuesta Secreta")]
    public string RespuestaSecreta { get; set; } = string.Empty;

    [Display(Name = "¿Autoriza envío de información al Correo?")]
    public bool AutorizaCorreo { get; set; } = true;

    [Display(Name = "¿Autoriza envío de información al Celular?")]
    public bool AutorizaCelular { get; set; } = true;

    [Required] [DataType(DataType.Password)] [Display(Name = "Clave")]
    [StringLength(4, MinimumLength = 4, ErrorMessage = "La clave debe tener 4 dígitos numéricos.")]
    public string Clave { get; set; } = string.Empty;

    [Required] [DataType(DataType.Password)] [Display(Name = "Confirmar Clave")]
    [Compare(nameof(Clave), ErrorMessage = "Las claves no coinciden.")]
    public string ConfirmarClave { get; set; } = string.Empty;
}
