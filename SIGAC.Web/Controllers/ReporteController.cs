using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIGAC.Web.Interfaces;
using SIGAC.Web.ViewModels;

namespace SIGAC.Web.Controllers
{
    [Authorize(Roles = "Administrador,Cajero")]
    public class ReporteController : Controller
    {
        private readonly IReporteService _reporteService;
        private readonly ISocioService _socioService;

        public ReporteController(
            IReporteService reporteService,
            ISocioService socioService)
        {
            _reporteService = reporteService;
            _socioService = socioService;
        }

        [HttpGet]
        public async Task<IActionResult> DeudasPorSocio(
            ReporteDeudasSocioViewModel model)
        {
            var socios = await _socioService.ListarAsync();
            model.Socios = socios.Select(s => new SelectListItem
            {
                Value = s.SocioId.ToString(),
                Text = s.Documento + " - " + s.Nombres + " " + s.Apellidos +
                    (s.Activo ? "" : " (Inactivo)")
            }).ToList();

            if (!ModelState.IsValid || !model.SocioId.HasValue)
            {
                return View(model);
            }

            try
            {
                model.Reporte = await _reporteService.ObtenerDeudasPorSocioAsync(
                    model.SocioId.Value);

                if (model.Reporte == null)
                {
                    return NotFound();
                }
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(nameof(model.SocioId), ex.Message);
            }

            return View(model);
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
