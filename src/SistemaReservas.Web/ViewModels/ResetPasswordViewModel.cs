using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.Web.ViewModels;

public class ResetPasswordViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;

    [Required] [DataType(DataType.Password)] [Display(Name = "Nueva Clave")]
    [StringLength(4, MinimumLength = 4)]
    public string NuevaClave { get; set; } = string.Empty;

    [Required] [DataType(DataType.Password)] [Display(Name = "Confirmar Nueva Clave")]
    [Compare(nameof(NuevaClave), ErrorMessage = "Las claves no coinciden.")]
    public string ConfirmarClave { get; set; } = string.Empty;
}
