namespace SIGAC.Web.Interfaces
{
    public interface INotificacionesService
    {
        Task NotificarPagoRegistradoAsync(int pagoId);
        Task NotificarDeudasGeneradasAsync(int cantidadDeudas);
    }
}
