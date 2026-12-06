using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SIGAC.Web.DTOs;

namespace SIGAC.Web.ViewModels
{
    public class PagoRegistroViewModel
    {
        [StringLength(250)]
        public string? Busqueda { get; set; }

        public List<int> DetalleDeudaIds { get; set; } = new();

        public bool Confirmar { get; set; }

        [BindNever]
        [ValidateNever]
        public List<DeudaListadoDto> CargosPendientes
        {
            get;
            set;
        } = new();
    }
}