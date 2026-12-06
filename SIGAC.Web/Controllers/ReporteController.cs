using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGAC.Web.Interfaces;
using SIGAC.Web.ViewModels;

namespace SIGAC.Web.Controllers
{
    [Authorize(Roles = "Administrador,Cajero")]
    public class ReporteController : Controller
    {
        private readonly IReporteService _reporteService;

        public ReporteController(
            IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        // REPORTE DE CAJA
        [HttpGet]
        public async Task<IActionResult> Caja(
            DateOnly? desde,
            DateOnly? hasta)
        {
            var hoy = DateOnly.FromDateTime(
                DateTime.UtcNow.AddHours(-5));

            var model = new ReporteCajaViewModel
            {
                Desde = desde ??
                    new DateOnly(hoy.Year, hoy.Month, 1),

                Hasta = hasta ?? hoy
            };

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                model.Pagos =
                    await _reporteService.ObtenerCajaAsync(
                        model.Desde,
                        model.Hasta);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View(model);
        }
    }
}