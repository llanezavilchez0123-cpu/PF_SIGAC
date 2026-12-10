using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGAC.Web.DTOs;
using SIGAC.Web.DTOs.Api;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;

namespace SIGAC.Web.Controllers.Api
{
    [ApiController]
    [Route("api/puestos")]
    [Authorize(Roles = "Administrador")]
    [AutoValidateAntiforgeryToken]
    public class PuestosApiController : ControllerBase
    {
        private readonly IPuestoService _puestoService;

        public PuestosApiController(IPuestoService puestoService)
        {
            _puestoService = puestoService;
        }

        [HttpGet]
        public async Task<ActionResult<List<PuestoRespuestaDto>>> Index()
        {
            var puestos = await _puestoService.ListarAsync();
            return Ok(puestos.Select(MapearRespuesta).ToList());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PuestoRespuestaDto>> Detalle(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var puesto = await _puestoService.ObtenerPorIdAsync(id);
            if (puesto == null)
            {
                return NotFound();
            }

            return Ok(MapearRespuesta(puesto));
        }

        [HttpPost]
        public async Task<ActionResult<PuestoRespuestaDto>> Registrar(
            PuestoRegistroDto datos)
        {
            var puesto = new Puesto
            {
                Codigo = datos.Codigo,
                Descripcion = datos.Descripcion,
                PropietarioId = datos.PropietarioId,
                Activo = true
            };

            try
            {
                if (!await _puestoService.RegistrarAsync(puesto))
                {
                    ModelState.AddModelError(nameof(datos.PropietarioId),
                        "El propietario no existe o no está habilitado.");
                    return ValidationProblem();
                }

                var registrado = await _puestoService.ObtenerPorIdAsync(
                    puesto.PuestoId);

                return CreatedAtAction(nameof(Detalle),
                    new { id = puesto.PuestoId },
                    registrado == null ? null : MapearRespuesta(registrado));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return ValidationProblem();
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Editar(int id, PuestoEdicionDto datos)
        {
            if (id != datos.PuestoId)
            {
                return BadRequest();
            }

            if (await _puestoService.ObtenerPorIdAsync(id) == null)
            {
                return NotFound();
            }

            var puesto = new Puesto
            {
                PuestoId = datos.PuestoId,
                Codigo = datos.Codigo,
                Descripcion = datos.Descripcion,
                PropietarioId = datos.PropietarioId,
                Activo = datos.Activo
            };

            try
            {
                if (!await _puestoService.EditarAsync(puesto))
                {
                    ModelState.AddModelError(nameof(datos.PropietarioId),
                        "No se pudo actualizar el puesto. Verifique el propietario.");
                    return ValidationProblem();
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return ValidationProblem();
            }
        }

        private static PuestoRespuestaDto MapearRespuesta(PuestoListadoDto puesto)
        {
            return new PuestoRespuestaDto
            {
                PuestoId = puesto.PuestoId,
                PropietarioId = puesto.PropietarioId,
                Codigo = puesto.Codigo,
                Descripcion = puesto.Descripcion,
                NombrePropietario = puesto.NombrePropietario,
                TipoPropietario = puesto.TipoPropietario,
                Activo = puesto.Activo
            };
        }
    }
}
