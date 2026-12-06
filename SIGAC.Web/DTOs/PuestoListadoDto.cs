namespace SIGAC.Web.DTOs
{
    public class PuestoListadoDto
    {
        public int PuestoId { get; set; }

        public int PropietarioId { get; set; }

        public string Codigo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public string NombrePropietario { get; set; }
            = string.Empty;

        public string TipoPropietario { get; set; }
            = string.Empty;

        public bool Activo { get; set; }
    }
}