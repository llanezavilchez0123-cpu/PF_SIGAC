using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGAC.Web.Interfaces;
using SIGAC.Web.ViewModels;

namespace SIGAC.Web.Controllers
{
    [Authorize(Roles = "Cajero")]
    public class PagoController : Controller
    {
        private readonly IPagoService _pagoService;
        private readonly IDeudaService _deudaService;

        // INYECCIÓN DE DEPENDENCIAS
        public PagoController(
            IPagoService pagoService,
            IDeudaService deudaService)
        {
            _pagoService = pagoService;
            _deudaService = deudaService;
        }

        // MOSTRAR FORMULARIO
        [HttpGet]
        public async Task<IActionResult> Registrar(
            string? busqueda)
        {
            var model = new PagoRegistroViewModel
            {
                Busqueda = busqueda
            };

            if (busqueda != null && busqueda.Length > 250)
            {
                ModelState.AddModelError(
                    nameof(model.Busqueda),
                    "La búsqueda no puede superar los 250 caracteres.");

                return View(model);
            }

            await CargarCargosAsync(model);

            return View(model);
        }

        // PROCESAR PAGO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(
            PagoRegistroViewModel model)
        {
            model.DetalleDeudaIds ??= new List<int>();

            if (model.DetalleDeudaIds.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(model.DetalleDeudaIds),
                    "Seleccione al menos un cargo pendiente.");
            }

            if (!model.Confirmar)
            {
                ModelState.AddModelError(
                    nameof(model.Confirmar),
                    "Debe confirmar el registro del pago.");
            }

            if (!int.TryParse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out int usuarioId))
            {
                return Challenge();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    int pagoId =
                        await _pagoService.RegistrarAsync(
                            model.DetalleDeudaIds,
                            usuarioId);

                    TempData["Mensaje"] =
                        $"Pago N.º {pagoId} registrado correctamente.";

                    return RedirectToAction(
                        nameof(Registrar),
                        new { busqueda = model.Busqueda });
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            // ACTUALIZAR LOS CARGOS Y SOLICITAR NUEVA CONFIRMACIÓN
            model.DetalleDeudaIds.Clear();
            model.Confirmar = false;

            await CargarCargosAsync(model);

            return View(model);
        }

        // CARGAR ÚNICAMENTE CARGOS PENDIENTES
        private async Task CargarCargosAsync(
            PagoRegistroViewModel model)
        {
            if (model.Busqueda?.Length > 250)
            {
                return;
            }

            model.CargosPendientes =
                await _deudaService.ListarAsync(
                    model.Busqueda,
                    "PENDIENTE");
        }
    }
}