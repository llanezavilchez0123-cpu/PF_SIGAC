namespace SIGAC.Web.Models
{
    public class Pago
    {
        public int PagoId { get; set; }

        public int UsuarioId { get; set; }

        public DateTime FechaPago { get; set; }

        public decimal Total { get; set; }
    }
}