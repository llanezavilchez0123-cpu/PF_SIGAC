using System.Collections.Generic;
using System.Threading.Tasks;

namespace SIGAC.Web.Interfaces
{
    public interface IPagoRepository
    {
        Task<int> RegistrarAsync(
            IReadOnlyCollection<int> detalleDeudaIds,
            int usuarioId);
    }
}