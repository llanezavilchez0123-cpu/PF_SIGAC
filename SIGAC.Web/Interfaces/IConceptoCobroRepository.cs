using SIGAC.Web.Models;

namespace SIGAC.Web.Interfaces
{
    public interface IConceptoCobroRepository
    {
        Task<List<ConceptoCobro>> ListarAsync();

        Task<ConceptoCobro?> ObtenerPorIdAsync(int id);

        Task<bool> RegistrarAsync(ConceptoCobro concepto);

        Task<bool> EditarAsync(ConceptoCobro concepto);
    }
}