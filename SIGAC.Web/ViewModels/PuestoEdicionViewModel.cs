using System.ComponentModel.DataAnnotations;

namespace SIGAC.Web.ViewModels
{
    public class PuestoEdicionViewModel : PuestoRegistroViewModel
    {
        [Range(1, int.MaxValue)]
        public int PuestoId { get; set; }

        [Display(Name = "Puesto activo")]
        public bool Activo { get; set; }
    }
}