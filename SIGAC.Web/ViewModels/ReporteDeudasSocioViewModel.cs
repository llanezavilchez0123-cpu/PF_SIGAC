using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIGAC.Web.DTOs;

namespace SIGAC.Web.ViewModels
{
    public class ReporteDeudasSocioViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un socio válido.")]
        [Display(Name = "Socio")]
        public int? SocioId { get; set; }

        [BindNever]
        [ValidateNever]
        public List<SelectListItem> Socios { get; set; } = new();

        [BindNever]
        [ValidateNever]
        public ReporteDeudasSocioDto? Reporte { get; set; }

        public decimal TotalPendiente => Reporte?.Cargos
            .Where(c => c.Estado == "PENDIENTE")
            .Sum(c => c.Importe) ?? 0;

        public decimal TotalPagado => Reporte?.Cargos
            .Sum(c => c.ImportePagado ?? 0) ?? 0;
    }
}
