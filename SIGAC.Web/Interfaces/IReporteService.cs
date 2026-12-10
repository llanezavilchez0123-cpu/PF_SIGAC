using SIGAC.Web.DTOs;

namespace SIGAC.Web.Interfaces
{
    public interface IReporteService
    {
        Task<ReporteDeudasSocioDto?> ObtenerDeudasPorSocioAsync(
            int socioId);

        Task<List<ReporteCajaDto>> ObtenerCajaAsync(
            DateOnly desde,
            DateOnly hasta);
    }
}
