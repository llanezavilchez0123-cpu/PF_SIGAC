using System.Data;
using Microsoft.Data.SqlClient;
using SIGAC.Web.Data;
using SIGAC.Web.DTOs;
using SIGAC.Web.Interfaces;

namespace SIGAC.Web.Repositories
{
    public class ReporteRepository : IReporteRepository
    {
        private readonly ConexionBD _conexionBD;

        public ReporteRepository(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        // REPORTE DE CAJA POR PERÍODO
        public async Task<List<ReporteCajaDto>> ObtenerCajaAsync(
            DateTime desdeUtc,
            DateTime hastaUtcExclusivo)
        {
            var lista = new List<ReporteCajaDto>();

            using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            const string sql = @"

                SELECT
                    p.PagoId,
                    p.FechaPago,
                    u.NombreUsuario AS Cajero,
                    p.Total,

                    COUNT(dp.DetallePagoId)
                        AS CantidadCargos

                FROM dbo.Pago p

                INNER JOIN dbo.Usuario u
                    ON p.UsuarioId = u.UsuarioId

                LEFT JOIN dbo.DetallePago dp
                    ON p.PagoId = dp.PagoId

                WHERE p.FechaPago >= @Desde

                    AND p.FechaPago < @HastaExclusivo

                GROUP BY
                    p.PagoId,
                    p.FechaPago,
                    u.NombreUsuario,
                    p.Total

                ORDER BY
                    p.FechaPago DESC,
                    p.PagoId DESC;
            ";

            using var comando =
                new SqlCommand(sql, conexion);

            comando.Parameters.Add(
                "@Desde",
                SqlDbType.DateTime2
            ).Value = desdeUtc;

            comando.Parameters.Add(
                "@HastaExclusivo",
                SqlDbType.DateTime2
            ).Value = hastaUtcExclusivo;

            using var reader =
                await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new ReporteCajaDto
                {
                    PagoId = reader.GetInt32(0),

                    FechaPagoUtc = reader.GetDateTime(1),

                    Cajero = reader.GetString(2),

                    Total = reader.GetDecimal(3),

                    CantidadCargos = reader.GetInt32(4)
                });
            }

            return lista;
        }
    }
}