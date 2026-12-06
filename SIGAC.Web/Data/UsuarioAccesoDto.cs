using SIGAC.Web.Models;

namespace SIGAC.Web.DTOs
{
    public class UsuarioAccesoDto
    {
        public Usuario Usuario { get; set; } = new Usuario();

        public string NombreRol { get; set; }
            = string.Empty;
    }
}