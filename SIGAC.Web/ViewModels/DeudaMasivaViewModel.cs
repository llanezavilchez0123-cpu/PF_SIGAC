using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SIGAC.Web.Models;

namespace SIGAC.Web.ViewModels
{
    public class DeudaMasivaViewModel
    {
        public List<int> ConceptoIds { get; set; } = new();

        public bool Confirmar { get; set; }

        [BindNever]
        [ValidateNever]
        public List<ConceptoCobro> Conceptos { get; set; } = new();

        [BindNever]
        [ValidateNever]
        public int CantidadPuestosActivos { get; set; }
    }
}