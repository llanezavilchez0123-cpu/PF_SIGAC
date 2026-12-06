using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIGAC.Web.DTOs;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;
using SIGAC.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace SIGAC.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PuestoController : Controller
    {
        private readonly IPuestoService _puestoService;

        // INYECCIÓN DE DEPENDENCIAS
        public PuestoController(IPuestoService puestoService)
        {
            _puestoService = puestoService;
        }

        // ==========================================
        // LISTAR PUESTOS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var puestos = await _puestoService.ListarAsync();

            return View(puestos);
        }

        // ==========================================
        // REGISTRAR PUESTO - GET
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Registrar()
        {
            var model = new PuestoRegistroViewModel();

            await CargarPropietariosAsync(model);

            return View(model);
        }

        // ==========================================
        // REGISTRAR PUESTO - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(
            PuestoRegistroViewModel model)
        {
            if (ModelState.IsValid)
            {
                var puesto = new Puesto
                {
                    Codigo = model.Codigo,
                    Descripcion = model.Descripcion,
                    PropietarioId = model.PropietarioId,
                    Activo = true
                };

                try
                {
                    bool registrado =
                        await _puestoService.RegistrarAsync(puesto);

                    if (registrado)
                    {
                        TempData["Mensaje"] =
                            "Puesto registrado correctamente.";

                        return RedirectToAction(nameof(Index));
                    }

                    ModelState.AddModelError(
                        nameof(model.PropietarioId),
                        "El propietario no existe o no está habilitado.");
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await CargarPropietariosAsync(model);

            return View(model);
        }

        // ==========================================
        // EDITAR PUESTO - GET
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var puesto =
                await _puestoService.ObtenerPorIdAsync(id);

            if (puesto == null)
            {
                return NotFound();
            }

            var model = new PuestoEdicionViewModel
            {
                PuestoId = puesto.PuestoId,
                Codigo = puesto.Codigo,
                Descripcion = puesto.Descripcion,
                PropietarioId = puesto.PropietarioId,
                Activo = puesto.Activo
            };

            await CargarPropietariosAsync(model, puesto);

            return View(model);
        }

        // ==========================================
        // EDITAR PUESTO - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id, PuestoEdicionViewModel model)
        {
            if (id != model.PuestoId)
            {
                return BadRequest();
            }

            var puestoActual =
                await _puestoService.ObtenerPorIdAsync(id);

            if (puestoActual == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var puesto = new Puesto
                {
                    PuestoId = model.PuestoId,
                    Codigo = model.Codigo,
                    Descripcion = model.Descripcion,
                    PropietarioId = model.PropietarioId,
                    Activo = model.Activo
                };

                try
                {
                    bool actualizado =
                        await _puestoService.EditarAsync(puesto);

                    if (actualizado)
                    {
                        TempData["Mensaje"] =
                            "Puesto actualizado correctamente.";

                        return RedirectToAction(nameof(Index));
                    }

                    ModelState.AddModelError(
                        "",
                        "No se pudo actualizar el puesto. Verifique el propietario.");
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await CargarPropietariosAsync(model, puestoActual);

            return View(model);
        }

        // ==========================================
        // CONSULTAR DETALLE DEL PUESTO
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var puesto =
                await _puestoService.ObtenerPorIdAsync(id);

            if (puesto == null)
            {
                return NotFound();
            }

            return View(puesto);
        }

        // ==========================================
        // CARGAR LISTA DE PROPIETARIOS
        // ==========================================

        private async Task CargarPropietariosAsync(
            PuestoRegistroViewModel model,
            PuestoListadoDto? puestoActual = null)
        {
            var propietarios =
                await _puestoService.ListarPropietariosAsync();

            model.Propietarios = propietarios.Select(p =>
                new SelectListItem
                {
                    Value = p.PropietarioId.ToString(),

                    Text = p.Nombre +
                        (p.Tipo == "A"
                            ? " (Asociación)"
                            : " (Socio)")
                }).ToList();

            // Conservar el propietario actual si está inactivo
            if (puestoActual != null &&
                !model.Propietarios.Any(p =>
                    p.Value == puestoActual.PropietarioId.ToString()))
            {
                model.Propietarios.Add(new SelectListItem
                {
                    Value = puestoActual.PropietarioId.ToString(),

                    Text = puestoActual.NombrePropietario +
                        " (Propietario actual - Inactivo)"
                });
            }
        }
    }
}