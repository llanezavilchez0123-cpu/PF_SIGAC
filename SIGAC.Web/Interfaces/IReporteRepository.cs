using SIGAC.Web.DTOs;

namespace SIGAC.Web.Interfaces
{
    public interface IReporteRepository
    {
        Task<ReporteDeudasSocioDto?> ObtenerDeudasPorSocioAsync(
            int socioId);

        Task<List<ReporteCajaDto>> ObtenerCajaAsync(
            DateTime desdeUtc,
            DateTime hastaUtcExclusivo);
    }
}
