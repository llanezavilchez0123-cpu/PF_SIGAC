using SIGAC.Web.Models;

namespace SIGAC.Web.Interfaces
{
    public interface ISocioService
    {
        Task<List<Socio>> ListarAsync();

        Task<bool> RegistrarAsync(Socio socio);

        Task<Socio?> ObtenerPorIdAsync(int id);

        Task<bool> EditarAsync(Socio socio);
    }
}