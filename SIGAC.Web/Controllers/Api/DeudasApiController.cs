using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGAC.Web.DTOs.Api;
using SIGAC.Web.Interfaces;

namespace SIGAC.Web.Controllers.Api
{
    [ApiController]
    [Route("api/deudas")]
    [Authorize(Roles = "Administrador,Cajero")]
    [AutoValidateAntiforgeryToken]
    public class DeudasApiController : ControllerBase
    {
        private readonly IDeudaService _deudaService;

        public DeudasApiController(IDeudaService deudaService)
        {
            _deudaService = deudaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<DeudaRespuestaDto>>> Index(
            [FromQuery] string? busqueda, [FromQuery] string? estado)
        {
            try
            {
                var deudas = await _deudaService.ListarAsync(busqueda, estado);
                return Ok(deudas.Select(d => new DeudaRespuestaDto
                {
                    DetalleDeudaId = d.DetalleDeudaId,
                    DeudaId = d.DeudaId,
                    PuestoId = d.PuestoId,
                    PropietarioId = d.PropietarioId,
                    CodigoPuesto = d.CodigoPuesto,
                    NombrePropietario = d.NombrePropietario,
                    ConceptoNombre = d.ConceptoNombre,
                    Importe = d.Importe,
                    Estado = d.Estado,
                    FechaGeneracionUtc = DateTime.SpecifyKind(
                        d.FechaGeneracion, DateTimeKind.Utc)
                }).ToList());
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return ValidationProblem();
            }
        }

        [HttpPost("individual")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<DeudaGeneradaRespuestaDto>> GenerarIndividual(
            DeudaIndividualDto datos)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out int usuarioId) || usuarioId <= 0)
            {
                return Challenge();
            }

            try
            {
                int deudaId = await _deudaService.GenerarIndividualAsync(
                    datos.PuestoId, datos.ConceptoIds, usuarioId);

                return StatusCode(StatusCodes.Status201Created,
                    new DeudaGeneradaRespuestaDto { DeudaId = deudaId });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return ValidationProblem();
            }
        }

        [HttpPost("masiva")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<DeudasGeneradasRespuestaDto>> GenerarMasiva(
            DeudaMasivaDto datos)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out int usuarioId) || usuarioId <= 0)
            {
                return Challenge();
            }

            try
            {
                int cantidad = await _deudaService.GenerarMasivaAsync(
                    datos.ConceptoIds, usuarioId);

                return StatusCode(StatusCodes.Status201Created,
                    new DeudasGeneradasRespuestaDto { CantidadDeudas = cantidad });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return ValidationProblem();
            }
        }
    }
}
