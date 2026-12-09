namespace SIGAC.Web.DTOs
{
    public class ReporteDeudasSocioDto
    {
        public int SocioId { get; set; }
        public string Documento { get; set; } = string.Empty;
        public string NombreSocio { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public List<ReportePuestoSocioDto> Puestos { get; set; } = new();
        public List<ReporteCargoSocioDto> Cargos { get; set; } = new();
    }

    public class ReportePuestoSocioDto
    {
        public int PuestoId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }
        public bool EsPropietarioActual { get; set; }
    }

    public class ReporteCargoSocioDto
    {
        public int DetalleDeudaId { get; set; }
        public int DeudaId { get; set; }
        public int PuestoId { get; set; }
        public string CodigoPuesto { get; set; } = string.Empty;
        public string ConceptoNombre { get; set; } = string.Empty;
        public decimal Importe { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaGeneracionUtc { get; set; }
        public int? PagoId { get; set; }
        public DateTime? FechaPagoUtc { get; set; }
        public decimal? ImportePagado { get; set; }
        public string? Cajero { get; set; }
    }
}
