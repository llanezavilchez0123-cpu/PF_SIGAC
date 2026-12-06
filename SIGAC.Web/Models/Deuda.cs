namespace SIGAC.Web.Models
{
    public class Deuda
    {
        public int DeudaId { get; set; }

        public int PuestoId { get; set; }

        public int PropietarioId { get; set; }

        public DateTime FechaGeneracion { get; set; }

        public int UsuarioId { get; set; }
    }
}