using System.ComponentModel.DataAnnotations;

namespace SIGAC.Web.ViewModels
{
    public class ConceptoEdicionViewModel : ConceptoRegistroViewModel
    {
        [Range(1, int.MaxValue)]
        public int ConceptoId { get; set; }

        [Display(Name = "Concepto activo")]
        public bool Activo { get; set; }
    }
}