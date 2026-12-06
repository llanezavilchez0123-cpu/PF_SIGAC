namespace SIGAC.Web.DTOs
{
    public class ReporteCajaDto
    {
        public int PagoId { get; set; }

        public DateTime FechaPagoUtc { get; set; }

        public string Cajero { get; set; } = string.Empty;

        public decimal Total { get; set; }

        public int CantidadCargos { get; set; }
    }
}