using System.ComponentModel.DataAnnotations;

namespace SIGAC.Web.ViewModels
{
    public class SocioEdicionViewModel : SocioRegistroViewModel
    {
        [Range(1, int.MaxValue)]
        public int SocioId { get; set; }

        [Display(Name = "Socio activo")]
        public bool Activo { get; set; }
    }
}