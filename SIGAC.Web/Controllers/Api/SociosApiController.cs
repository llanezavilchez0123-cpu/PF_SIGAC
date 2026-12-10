using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGAC.Web.DTOs.Api;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;

namespace SIGAC.Web.Controllers.Api
{
    [ApiController]
    [Route("api/socios")]
    [Authorize(Roles = "Administrador")]
    [AutoValidateAntiforgeryToken]
    public class SociosApiController : ControllerBase
    {
        private readonly ISocioService _socioService;

        public SociosApiController(ISocioService socioService)
        {
            _socioService = socioService;
        }

        [HttpGet]
        public async Task<ActionResult<List<SocioRespuestaDto>>> Index()
        {
            var socios = await _socioService.ListarAsync();
            return Ok(socios.Select(MapearRespuesta).ToList());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SocioRespuestaDto>> Detalle(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var socio = await _socioService.ObtenerPorIdAsync(id);
            if (socio == null)
            {
                return NotFound();
            }

            return Ok(MapearRespuesta(socio));
        }

        [HttpPost]
        public async Task<ActionResult<SocioRespuestaDto>> Registrar(
            SocioRegistroDto datos)
        {
            var socio = new Socio
            {
                Documento = datos.Documento,
                Nombres = datos.Nombres,
                Apellidos = datos.Apellidos,
                Telefono = datos.Telefono,
                Activo = true
            };

            try
            {
                bool registrado = await _socioService.RegistrarAsync(socio);
                if (!registrado)
                {
                    ModelState.AddModelError(nameof(datos.Documento),
                        "Ya existe un socio con este documento.");
                    return ValidationProblem();
                }

                return CreatedAtAction(nameof(Detalle),
                    new { id = socio.SocioId }, MapearRespuesta(socio));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return ValidationProblem();
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Editar(int id, SocioEdicionDto datos)
        {
            if (id != datos.SocioId)
            {
                return BadRequest();
            }

            if (await _socioService.ObtenerPorIdAsync(id) == null)
            {
                return NotFound();
            }

            var socio = new Socio
            {
                SocioId = datos.SocioId,
                Documento = datos.Documento,
                Nombres = datos.Nombres,
                Apellidos = datos.Apellidos,
                Telefono = datos.Telefono,
                Activo = datos.Activo
            };

            try
            {
                if (!await _socioService.EditarAsync(socio))
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return ValidationProblem();
            }
        }

        private static SocioRespuestaDto MapearRespuesta(Socio socio)
        {
            return new SocioRespuestaDto
            {
                SocioId = socio.SocioId,
                Documento = socio.Documento,
                Nombres = socio.Nombres,
                Apellidos = socio.Apellidos,
                Telefono = socio.Telefono,
                Activo = socio.Activo
            };
        }
    }
}
