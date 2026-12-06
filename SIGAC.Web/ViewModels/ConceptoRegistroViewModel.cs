using System.ComponentModel.DataAnnotations;

namespace SIGAC.Web.ViewModels
{
    public class ConceptoRegistroViewModel
    {
        [Required(ErrorMessage = "Ingrese el nombre del concepto.")]
        [StringLength(100)]
        [Display(Name = "Nombre del concepto")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el importe referencial.")]
        [Display(Name = "Importe referencial (S/)")]
        public decimal? ImporteReferencial { get; set; }
    }
}