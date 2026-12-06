using System.ComponentModel.DataAnnotations;

namespace SIGAC.Web.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingrese su usuario.")]
        [StringLength(80)]
        [Display(Name = "Usuario")]
        public string NombreUsuario { get; set; }
            = string.Empty;

        [Required(ErrorMessage = "Ingrese su contraseña.")]
        [StringLength(256)]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Clave { get; set; }
            = string.Empty;
    }
}