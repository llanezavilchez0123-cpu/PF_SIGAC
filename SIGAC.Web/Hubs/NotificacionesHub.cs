using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SIGAC.Web.Hubs
{
    [Authorize(Roles = "Administrador,Cajero")]
    public class NotificacionesHub : Hub
    {
        // Solo publica el servidor, después de confirmar la operación en SQL.
    }
}
