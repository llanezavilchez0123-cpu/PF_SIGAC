namespace SIGAC.Web.DTOs
{
    public class UsuarioSesionDto
    {
        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; }
            = string.Empty;

        public string NombreRol { get; set; }
            = string.Empty;
    }
}