using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIGAC.Web.Interfaces;
using SIGAC.Web.ViewModels;

namespace SIGAC.Web.Controllers
{
    [Authorize(Roles = "Administrador,Cajero")]
    public class DeudaController : Controller
    {
        private readonly IDeudaService _deudaService;
        private readonly IPuestoService _puestoService;
        private readonly IConceptoCobroService _conceptoService;

        public DeudaController(
            IDeudaService deudaService,
            IPuestoService puestoService,
            IConceptoCobroService conceptoService)
        {
            _deudaService = deudaService;
            _puestoService = puestoService;
            _conceptoService = conceptoService;
        }

        // MOSTRAR FORMULARIO
        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GenerarIndividual()
        {
            var model = new DeudaGeneracionViewModel();

            await CargarDatosAsync(model);

            return View(model);
        }

        // GENERAR DEUDA INDIVIDUAL
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GenerarIndividual(
            DeudaGeneracionViewModel model)
        {
            model.ConceptoIds ??= new List<int>();

            if (model.ConceptoIds.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(model.ConceptoIds),
                    "Seleccione al menos un concepto de cobro.");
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
                    int deudaId = await _deudaService
                        .GenerarIndividualAsync(
                            model.PuestoId,
                            model.ConceptoIds,
                            usuarioId
                        );

                    TempData["Mensaje"] =
                        $"Deuda N.º {deudaId} generada correctamente.";

                    return RedirectToAction(
                        nameof(GenerarIndividual));
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await CargarDatosAsync(model);

            return View(model);
        }

        // CARGAR PUESTOS Y CONCEPTOS ACTIVOS
        private async Task CargarDatosAsync(
            DeudaGeneracionViewModel model)
        {
            var puestos =
                await _puestoService.ListarAsync();

            model.Puestos = puestos
                .Where(p => p.Activo)
                .Select(p => new SelectListItem
                {
                    Value = p.PuestoId.ToString(),

                    Text = p.Codigo + " - " +
                           p.NombrePropietario
                })
                .ToList();

            var conceptos =
                await _conceptoService.ListarAsync();

            model.Conceptos = conceptos
                .Where(c => c.Activo)
                .ToList();
        }
        // MOSTRAR FORMULARIO DE GENERACIÓN MASIVA
        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GenerarMasiva()
        {
            var model = new DeudaMasivaViewModel();

            await CargarDatosMasivosAsync(model);

            return View(model);
        }

        // PROCESAR GENERACIÓN MASIVA
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GenerarMasiva(
            DeudaMasivaViewModel model)
        {
            model.ConceptoIds ??= new List<int>();

            if (model.ConceptoIds.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(model.ConceptoIds),
                    "Seleccione al menos un concepto de cobro.");
            }

            if (!model.Confirmar)
            {
                ModelState.AddModelError(
                    nameof(model.Confirmar),
                    "Debe confirmar la generación masiva.");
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
                    int cantidadDeudas =
                        await _deudaService.GenerarMasivaAsync(
                            model.ConceptoIds,
                            usuarioId);

                    TempData["Mensaje"] =
                        $"Se generaron {cantidadDeudas} deudas correctamente.";

                    return RedirectToAction(nameof(GenerarMasiva));
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await CargarDatosMasivosAsync(model);

            return View(model);
        }

        // CARGAR DATOS PARA LA GENERACIÓN MASIVA
        private async Task CargarDatosMasivosAsync(
            DeudaMasivaViewModel model)
        {
            var puestos = await _puestoService.ListarAsync();

            model.CantidadPuestosActivos =
                puestos.Count(p => p.Activo);

            var conceptos = await _conceptoService.ListarAsync();

            model.Conceptos = conceptos
                .Where(c => c.Activo)
                .ToList();
        }
        // CONSULTAR DEUDAS
        [HttpGet]
        public async Task<IActionResult> Index(
            string? busqueda,
            string? estado)
        {
            ViewBag.Busqueda = busqueda;

            ViewBag.Estado = estado;

            try
            {
                var deudas = await _deudaService.ListarAsync(
                    busqueda,
                    estado);

                return View(deudas);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(
                    new List<SIGAC.Web.DTOs.DeudaListadoDto>());
            }
        }
    }
}