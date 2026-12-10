using System.ComponentModel.DataAnnotations;

namespace SIGAC.Web.DTOs.Api
{
    public class DeudaGeneracionDto
    {
        [Required(ErrorMessage = "Seleccione los conceptos de cobro.")]
        [MinLength(1, ErrorMessage = "Seleccione al menos un concepto de cobro.")]
        [MaxLength(100, ErrorMessage = "Seleccione como máximo 100 conceptos.")]
        public List<int> ConceptoIds { get; set; } = new();
    }

    public class DeudaIndividualDto : DeudaGeneracionDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un puesto comercial.")]
        public int PuestoId { get; set; }
    }

    public class DeudaMasivaDto : DeudaGeneracionDto
    {
        [Range(typeof(bool), "true", "true",
            ErrorMessage = "Debe confirmar la generación masiva.")]
        public bool Confirmar { get; set; }
    }

    public class DeudaRespuestaDto
    {
        public int DetalleDeudaId { get; set; }
        public int DeudaId { get; set; }
        public int PuestoId { get; set; }
        public int PropietarioId { get; set; }
        public string CodigoPuesto { get; set; } = string.Empty;
        public string NombrePropietario { get; set; } = string.Empty;
        public string ConceptoNombre { get; set; } = string.Empty;
        public decimal Importe { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaGeneracionUtc { get; set; }
    }

    public class DeudaGeneradaRespuestaDto
    {
        public int DeudaId { get; set; }
    }

    public class DeudasGeneradasRespuestaDto
    {
        public int CantidadDeudas { get; set; }
    }
}
