using SIGAC.Web.DTOs;

namespace SIGAC.Web.Interfaces
{
    public interface IAutenticacionService
    {
        Task<UsuarioSesionDto?> AutenticarAsync(
            string nombreUsuario,
            string clave);
    }
}