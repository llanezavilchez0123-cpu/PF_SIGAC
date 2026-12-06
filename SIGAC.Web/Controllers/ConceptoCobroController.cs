using Microsoft.AspNetCore.Mvc;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;
using SIGAC.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace SIGAC.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ConceptoCobroController : Controller
    {
        private readonly IConceptoCobroService _conceptoService;

        public ConceptoCobroController(
            IConceptoCobroService conceptoService)
        {
            _conceptoService = conceptoService;
        }

        // ==========================================
        // LISTAR CONCEPTOS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var conceptos = await _conceptoService.ListarAsync();

            return View(conceptos);
        }

        // ==========================================
        // REGISTRAR - GET
        // ==========================================

        [HttpGet]
        public IActionResult Registrar()
        {
            return View(new ConceptoRegistroViewModel());
        }

        // ==========================================
        // REGISTRAR - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(
            ConceptoRegistroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var concepto = new ConceptoCobro
            {
                Nombre = model.Nombre,
                ImporteReferencial =
                    model.ImporteReferencial.GetValueOrDefault(),
                Activo = true
            };

            try
            {
                bool registrado =
                    await _conceptoService.RegistrarAsync(concepto);

                if (registrado)
                {
                    TempData["Mensaje"] =
                        "Concepto registrado correctamente.";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("",
                    "No se pudo registrar el concepto.");
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View(model);
        }

        // ==========================================
        // EDITAR - GET
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var concepto =
                await _conceptoService.ObtenerPorIdAsync(id);

            if (concepto == null)
            {
                return NotFound();
            }

            var model = new ConceptoEdicionViewModel
            {
                ConceptoId = concepto.ConceptoId,
                Nombre = concepto.Nombre,
                ImporteReferencial = concepto.ImporteReferencial,
                Activo = concepto.Activo
            };

            return View(model);
        }

        // ==========================================
        // EDITAR - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id, ConceptoEdicionViewModel model)
        {
            if (id != model.ConceptoId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var concepto = new ConceptoCobro
            {
                ConceptoId = model.ConceptoId,
                Nombre = model.Nombre,
                ImporteReferencial =
                    model.ImporteReferencial.GetValueOrDefault(),
                Activo = model.Activo
            };

            try
            {
                bool actualizado =
                    await _conceptoService.EditarAsync(concepto);

                if (!actualizado)
                {
                    return NotFound();
                }

                TempData["Mensaje"] =
                    "Concepto actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View(model);
        }
    }
}