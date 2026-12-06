using Microsoft.AspNetCore.Mvc;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;
using SIGAC.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace SIGAC.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class SocioController : Controller
    {

        private readonly ISocioService _socioService;

        public SocioController(ISocioService socioService)
        {
            _socioService = socioService;
        }

        // LISTAR SOCIOS
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var socios = await _socioService.ListarAsync();

            return View(socios);
        }

        // MOSTRAR FORMULARIO
        [HttpGet]
        public IActionResult Registrar()
        {
            return View(new SocioRegistroViewModel());
        }

        // PROCESAR FORMULARIO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(
            SocioRegistroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var socio = new Socio
            {
                Documento = model.Documento,
                Nombres = model.Nombres,
                Apellidos = model.Apellidos,
                Telefono = model.Telefono,
                Activo = true
            };

            try
            {
                bool registrado =
                    await _socioService.RegistrarAsync(socio);

                if (!registrado)
                {
                    ModelState.AddModelError(
                        nameof(model.Documento),
                        "Ya existe un socio con este documento.");

                    return View(model);
                }

                TempData["Mensaje"] =
                    "Socio registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var socio = await _socioService.ObtenerPorIdAsync(id);

            if (socio == null)
            {
                return NotFound();
            }

            var model = new SocioEdicionViewModel
            {
                SocioId = socio.SocioId,
                Documento = socio.Documento,
                Nombres = socio.Nombres,
                Apellidos = socio.Apellidos,
                Telefono = socio.Telefono,
                Activo = socio.Activo
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
    int id, SocioEdicionViewModel model)
        {
            if (id != model.SocioId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var socio = new Socio
            {
                SocioId = model.SocioId,
                Documento = model.Documento,
                Nombres = model.Nombres,
                Apellidos = model.Apellidos,
                Telefono = model.Telefono,
                Activo = model.Activo
            };

            try
            {
                bool actualizado =
                    await _socioService.EditarAsync(socio);

                if (!actualizado)
                {
                    return NotFound();
                }

                TempData["Mensaje"] =
                    "Socio actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var socio = await _socioService.ObtenerPorIdAsync(id);

            if (socio == null)
            {
                return NotFound();
            }

            return View(socio);
        }
    }
}