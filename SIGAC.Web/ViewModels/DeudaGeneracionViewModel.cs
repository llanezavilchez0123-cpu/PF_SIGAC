using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SIGAC.Web.Models;

namespace SIGAC.Web.ViewModels
{
    public class DeudaGeneracionViewModel
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione un puesto comercial.")]
        [Display(Name = "Puesto comercial")]
        public int PuestoId { get; set; }

        public List<int> ConceptoIds { get; set; } = new();

        [BindNever]
        [ValidateNever]
        public List<SelectListItem> Puestos { get; set; }
            = new();

        [BindNever]
        [ValidateNever]
        public List<ConceptoCobro> Conceptos { get; set; }
            = new();
    }
}