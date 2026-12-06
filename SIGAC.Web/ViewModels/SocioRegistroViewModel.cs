using System.ComponentModel.DataAnnotations;

namespace SIGAC.Web.ViewModels
{
    public class SocioRegistroViewModel
    {
        [Required(ErrorMessage = "Ingrese el documento.")]
        [StringLength(20)]
        [Display(Name = "Documento de identidad")]
        public string Documento { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese los nombres.")]
        [StringLength(120)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese los apellidos.")]
        [StringLength(120)]
        public string Apellidos { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }
    }
}