using Microsoft.AspNetCore.SignalR;
using SIGAC.Web.Hubs;
using SIGAC.Web.Interfaces;

namespace SIGAC.Web.Services
{
    public class NotificacionesService : INotificacionesService
    {
        private readonly IHubContext<NotificacionesHub> _hubContext;
        private readonly ILogger<NotificacionesService> _logger;

        public NotificacionesService(
            IHubContext<NotificacionesHub> hubContext,
            ILogger<NotificacionesService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        public Task NotificarPagoRegistradoAsync(int pagoId) =>
            PublicarAsync("PagoRegistrado", new
            {
                PagoId = pagoId,
                Mensaje = $"Se registró el pago N.º {pagoId}.",
                FechaUtc = DateTime.UtcNow
            });

        public Task NotificarDeudasGeneradasAsync(int cantidadDeudas) =>
            PublicarAsync("DeudasGeneradas", new
            {
                CantidadDeudas = cantidadDeudas,
                Mensaje = $"Se generaron {cantidadDeudas} deudas masivamente.",
                FechaUtc = DateTime.UtcNow
            });

        private async Task PublicarAsync(string evento, object notificacion)
        {
            try
            {
                // Todas las conexiones del hub ya requieren un rol del módulo.
                using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await _hubContext.Clients.All.SendAsync(
                    evento, notificacion, limite.Token);
            }
            catch (Exception ex)
            {
                // La escritura ya está confirmada: no presentarla como fallida
                // ni inducir al usuario a repetir el pago o la generación masiva.
                _logger.LogWarning(ex,
                    "No se pudo publicar la notificación {Evento}.", evento);
            }
        }
    }
}
