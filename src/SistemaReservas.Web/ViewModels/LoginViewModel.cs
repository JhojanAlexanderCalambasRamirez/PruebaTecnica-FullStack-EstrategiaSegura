using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "El número de documento es obligatorio.")]
    [Display(Name = "Nro Documento")]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Required(ErrorMessage = "La clave es obligatoria.")]
    [DataType(DataType.Password)]
    [StringLength(4, MinimumLength = 4, ErrorMessage = "La clave debe tener 4 dígitos.")]
    [Display(Name = "Clave")]
    public string Clave { get; set; } = string.Empty;

    [Display(Name = "Recordarme")]
    public bool Recordar { get; set; }
}
