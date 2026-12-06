namespace SIGAC.Web.Models
{
    public class DetallePago
    {
        public int DetallePagoId { get; set; }

        public int PagoId { get; set; }

        public int DetalleDeudaId { get; set; }

        public decimal Importe { get; set; }
    }
}