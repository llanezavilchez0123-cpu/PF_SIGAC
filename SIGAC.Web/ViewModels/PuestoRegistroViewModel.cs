using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SIGAC.Web.ViewModels
{
    public class PuestoRegistroViewModel
    {
        [Required(ErrorMessage = "Ingrese el código.")]
        [StringLength(20)]
        [Display(Name = "Código del puesto")]
        public string Codigo { get; set; } = string.Empty;

        [StringLength(150)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione un propietario.")]
        [Display(Name = "Propietario")]
        public int PropietarioId { get; set; }

        [BindNever]
        [ValidateNever]
        public List<SelectListItem> Propietarios { get; set; }
            = new List<SelectListItem>();
    }
}