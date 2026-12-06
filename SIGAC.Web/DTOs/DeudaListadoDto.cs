namespace SIGAC.Web.DTOs
{
    public class DeudaListadoDto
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

        public DateTime FechaGeneracion { get; set; }
    }
}