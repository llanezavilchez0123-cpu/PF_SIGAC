using SIGAC.Web.DTOs;
using SIGAC.Web.Interfaces;

namespace SIGAC.Web.Services
{
    public class ReporteService : IReporteService
    {
        private readonly IReporteRepository _reporteRepository;

        public ReporteService(
            IReporteRepository reporteRepository)
        {
            _reporteRepository = reporteRepository;
        }

        public async Task<ReporteDeudasSocioDto?> ObtenerDeudasPorSocioAsync(
            int socioId)
        {
            if (socioId <= 0)
            {
                throw new ArgumentException("Seleccione un socio válido.");
            }

            return await _reporteRepository.ObtenerDeudasPorSocioAsync(
                socioId);
        }

        // GENERAR REPORTE DE CAJA
        public async Task<List<ReporteCajaDto>> ObtenerCajaAsync(
            DateOnly desde,
            DateOnly hasta)
        {
            if (desde > hasta)
            {
                throw new ArgumentException(
                    "La fecha inicial no puede ser mayor " +
                    "que la fecha final.");
            }

            if (hasta == DateOnly.MaxValue)
            {
                throw new ArgumentException(
                    "La fecha final no es válida.");
            }

            // HORARIO CONTABLE: PERÚ (UTC-5)
            var desfase = TimeSpan.FromHours(-5);

            var desdeUtc = new DateTimeOffset(
                desde.ToDateTime(TimeOnly.MinValue),
                desfase
            ).UtcDateTime;

            var hastaUtcExclusivo = new DateTimeOffset(
                hasta.AddDays(1).ToDateTime(TimeOnly.MinValue),
                desfase
            ).UtcDateTime;

            return await _reporteRepository.ObtenerCajaAsync(
                desdeUtc,
                hastaUtcExclusivo);
        }
    }
}
