namespace SIGAC.Web.Models
{
    public class ConceptoCobro
    {
        public int ConceptoId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public decimal ImporteReferencial { get; set; }

        public bool Activo { get; set; } = true;
    }
}