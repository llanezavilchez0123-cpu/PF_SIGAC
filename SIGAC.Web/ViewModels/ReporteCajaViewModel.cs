using SIGAC.Web.DTOs;

namespace SIGAC.Web.ViewModels
{
    public class ReporteCajaViewModel
    {
        public DateOnly Desde { get; set; }

        public DateOnly Hasta { get; set; }

        public List<ReporteCajaDto> Pagos { get; set; }
            = new();

        public int CantidadPagos =>
            Pagos.Count;

        public int CantidadCargos =>
            Pagos.Sum(p => p.CantidadCargos);

        public decimal TotalRecaudado =>
            Pagos.Sum(p => p.Total);

        public decimal PromedioPago =>
            CantidadPagos > 0
                ? TotalRecaudado / CantidadPagos
                : 0;
    }
}