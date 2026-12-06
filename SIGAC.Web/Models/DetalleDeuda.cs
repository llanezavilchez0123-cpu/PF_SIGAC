namespace SIGAC.Web.Models
{
    public class DetalleDeuda
    {
        public int DetalleDeudaId { get; set; }

        public int DeudaId { get; set; }

        public int ConceptoId { get; set; }

        public string ConceptoNombre { get; set; }
            = string.Empty;

        public decimal Importe { get; set; }

        public string Estado { get; set; }
            = "PENDIENTE";
    }
}