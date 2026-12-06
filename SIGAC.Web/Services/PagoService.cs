using SIGAC.Web.Interfaces;

namespace SIGAC.Web.Services
{
    public class PagoService : IPagoService
    {
        private readonly IPagoRepository _pagoRepository;

        public PagoService(IPagoRepository pagoRepository)
        {
            _pagoRepository = pagoRepository;
        }

        // REGISTRAR PAGO
        public async Task<int> RegistrarAsync(
            IReadOnlyCollection<int> detalleDeudaIds,
            int usuarioId)
        {
            if (usuarioId <= 0)
            {
                throw new ArgumentException(
                    "El usuario no es válido.");
            }

            if (detalleDeudaIds == null ||
                detalleDeudaIds.Count == 0)
            {
                throw new ArgumentException(
                    "Seleccione al menos un cargo pendiente.");
            }

            var ids = detalleDeudaIds
                .Distinct()
                .ToArray();

            if (ids.Length > 100 ||
                ids.Any(id => id <= 0))
            {
                throw new ArgumentException(
                    "La selección de cargos no es válida.");
            }

            return await _pagoRepository
                .RegistrarAsync(ids, usuarioId);
        }
    }
}