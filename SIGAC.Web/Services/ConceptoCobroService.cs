using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;

namespace SIGAC.Web.Services
{
    public class ConceptoCobroService : IConceptoCobroService
    {
        private readonly IConceptoCobroRepository _conceptoRepository;

        public ConceptoCobroService(
            IConceptoCobroRepository conceptoRepository)
        {
            _conceptoRepository = conceptoRepository;
        }

        // LISTAR
        public async Task<List<ConceptoCobro>> ListarAsync()
        {
            return await _conceptoRepository.ListarAsync();
        }

        // CONSULTAR POR ID
        public async Task<ConceptoCobro?> ObtenerPorIdAsync(int id)
        {
            return await _conceptoRepository.ObtenerPorIdAsync(id);
        }

        // REGISTRAR
        public async Task<bool> RegistrarAsync(
            ConceptoCobro concepto)
        {
            ValidarConcepto(concepto);

            concepto.Activo = true;

            return await _conceptoRepository
                .RegistrarAsync(concepto);
        }

        // EDITAR
        public async Task<bool> EditarAsync(
            ConceptoCobro concepto)
        {
            if (concepto.ConceptoId <= 0)
            {
                throw new ArgumentException(
                    "El identificador del concepto no es válido.");
            }

            ValidarConcepto(concepto);

            return await _conceptoRepository
                .EditarAsync(concepto);
        }

        // REGLAS DE NEGOCIO
        private void ValidarConcepto(ConceptoCobro concepto)
        {
            concepto.Nombre = concepto.Nombre.Trim();

            if (string.IsNullOrWhiteSpace(concepto.Nombre))
            {
                throw new ArgumentException(
                    "Ingrese el nombre del concepto.");
            }

            if (concepto.Nombre.Length > 100)
            {
                throw new ArgumentException(
                    "El nombre no puede superar los 100 caracteres.");
            }

            if (concepto.ImporteReferencial <= 0)
            {
                throw new ArgumentException(
                    "El importe debe ser mayor que cero.");
            }

            if (concepto.ImporteReferencial > 9999999999.99m)
            {
                throw new ArgumentException(
                    "El importe supera el máximo permitido.");
            }

            if (decimal.Round(concepto.ImporteReferencial, 2)
                != concepto.ImporteReferencial)
            {
                throw new ArgumentException(
                    "El importe solo puede tener dos decimales.");
            }
        }
    }
}