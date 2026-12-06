using SIGAC.Web.DTOs;

namespace SIGAC.Web.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<UsuarioAccesoDto?> ObtenerPorNombreAsync(
            string nombreUsuario);

        Task<bool> CrearSiNoExisteAsync(
            string nombreUsuario,
            string claveHash,
            string nombreRol);
    }
}