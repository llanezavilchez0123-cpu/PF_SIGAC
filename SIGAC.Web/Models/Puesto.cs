namespace SIGAC.Web.Models
{
    public class Puesto
    {
        public int PuestoId { get; set; }

        public int PropietarioId { get; set; }

        public string Codigo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;
    }
}