using System.Globalization;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using SIGAC.Web.Interfaces;

namespace SIGAC.Web.Grpc
{
    [Authorize(Roles = "Administrador,Cajero")]
    public class ReportesGrpcService : Reportes.ReportesBase
    {
        private readonly IReporteService _reporteService;

        public ReportesGrpcService(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        // El nombre de la operación lo define el contrato Protobuf.
        public override async Task<DeudasPorSocioRespuesta> ObtenerDeudasPorSocio(
            DeudasPorSocioSolicitud solicitud,
            ServerCallContext contexto)
        {
            DTOs.ReporteDeudasSocioDto? reporte;
            try
            {
                reporte = await _reporteService.ObtenerDeudasPorSocioAsync(
                    solicitud.SocioId);
            }
            catch (ArgumentException ex)
            {
                throw new RpcException(new Status(
                    StatusCode.InvalidArgument, ex.Message));
            }

            if (reporte == null)
            {
                throw new RpcException(new Status(
                    StatusCode.NotFound, "El socio no existe."));
            }

            var respuesta = new DeudasPorSocioRespuesta
            {
                SocioId = reporte.SocioId,
                Documento = reporte.Documento,
                NombreSocio = reporte.NombreSocio,
                Activo = reporte.Activo,
                TotalPendiente = FormatearImporte(reporte.Cargos
                    .Where(c => c.Estado == "PENDIENTE").Sum(c => c.Importe)),
                TotalPagado = FormatearImporte(reporte.Cargos
                    .Sum(c => c.ImportePagado ?? 0))
            };

            foreach (var puesto in reporte.Puestos)
            {
                var destino = new PuestoSocio
                {
                    PuestoId = puesto.PuestoId,
                    Codigo = puesto.Codigo,
                    Activo = puesto.Activo,
                    EsPropietarioActual = puesto.EsPropietarioActual
                };

                if (puesto.Descripcion != null)
                {
                    destino.Descripcion = puesto.Descripcion;
                }

                respuesta.Puestos.Add(destino);
            }

            foreach (var cargo in reporte.Cargos)
            {
                var destino = new CargoSocio
                {
                    DetalleDeudaId = cargo.DetalleDeudaId,
                    DeudaId = cargo.DeudaId,
                    PuestoId = cargo.PuestoId,
                    CodigoPuesto = cargo.CodigoPuesto,
                    ConceptoNombre = cargo.ConceptoNombre,
                    Importe = FormatearImporte(cargo.Importe),
                    Estado = cargo.Estado,
                    FechaGeneracionUtc = ConvertirFechaUtc(cargo.FechaGeneracionUtc)
                };

                if (cargo.PagoId.HasValue)
                {
                    destino.PagoId = cargo.PagoId.Value;
                }

                if (cargo.FechaPagoUtc.HasValue)
                {
                    destino.FechaPagoUtc = ConvertirFechaUtc(cargo.FechaPagoUtc.Value);
                }

                if (cargo.ImportePagado.HasValue)
                {
                    destino.ImportePagado = FormatearImporte(cargo.ImportePagado.Value);
                }

                if (cargo.Cajero != null)
                {
                    destino.Cajero = cargo.Cajero;
                }

                respuesta.Cargos.Add(destino);
            }

            return respuesta;
        }

        private static string FormatearImporte(decimal importe) =>
            importe.ToString("F2", CultureInfo.InvariantCulture);

        // SQL Server almacena UTC en datetime2, que se lee sin DateTimeKind.
        private static Timestamp ConvertirFechaUtc(DateTime fecha) =>
            Timestamp.FromDateTime(DateTime.SpecifyKind(fecha, DateTimeKind.Utc));
    }
}
