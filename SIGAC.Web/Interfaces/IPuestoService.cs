using SIGAC.Web.DTOs;
using SIGAC.Web.Models;

namespace SIGAC.Web.Interfaces
{
    public interface IPuestoService
    {
        Task<List<PuestoListadoDto>> ListarAsync();

        Task<List<PropietarioOpcionDto>> ListarPropietariosAsync();

        Task<bool> RegistrarAsync(Puesto puesto);

        Task<PuestoListadoDto?> ObtenerPorIdAsync(int id);

        Task<bool> EditarAsync(Puesto puesto);
    }
}