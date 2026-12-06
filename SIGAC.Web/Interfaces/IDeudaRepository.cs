using SIGAC.Web.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SIGAC.Web.Interfaces
{
    public interface IDeudaRepository
    {
        Task<int> GenerarIndividualAsync(
            int puestoId,
            IReadOnlyCollection<int> conceptoIds,
            int usuarioId);

        Task<int> GenerarMasivaAsync(
            IReadOnlyCollection<int> conceptoIds,
            int usuarioId);
        Task<List<DeudaListadoDto>> ListarAsync(
            string? busqueda = null,
            string? estado = null);
    }
}