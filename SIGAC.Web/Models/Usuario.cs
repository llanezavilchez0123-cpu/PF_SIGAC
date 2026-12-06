namespace SIGAC.Web.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }

        public int RolId { get; set; }

        public string NombreUsuario { get; set; }
            = string.Empty;

        public string ClaveHash { get; set; }
            = string.Empty;

        public bool Activo { get; set; } = true;
    }
}