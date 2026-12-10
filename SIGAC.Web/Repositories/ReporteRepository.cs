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

        public async Task<ReporteDeudasSocioDto?> ObtenerDeudasPorSocioAsync(
            int socioId)
        {
            await using var conexion = _conexionBD.ObtenerConexion();
            await conexion.OpenAsync();

            const string sql = @"
                SELECT SocioId, Documento,
                    CONCAT(Nombres, ' ', Apellidos) AS NombreSocio,
                    Activo
                FROM dbo.Socio
                WHERE SocioId = @SocioId;

                -- Incluir puestos actuales sin cargos y puestos con historial.
                SELECT pu.PuestoId, pu.Codigo, pu.Descripcion, pu.Activo,
                    CAST(CASE WHEN pr.SocioId = @SocioId
                        THEN 1 ELSE 0 END AS BIT) AS EsPropietarioActual
                FROM dbo.Puesto pu
                INNER JOIN dbo.Propietario pr
                    ON pu.PropietarioId = pr.PropietarioId
                WHERE pr.SocioId = @SocioId
                    OR EXISTS
                    (
                        SELECT 1
                        FROM dbo.Deuda d
                        INNER JOIN dbo.Propietario propietarioDeuda
                            ON d.PropietarioId = propietarioDeuda.PropietarioId
                        WHERE d.PuestoId = pu.PuestoId
                            AND propietarioDeuda.SocioId = @SocioId
                    )
                ORDER BY pu.Codigo;

                -- La titularidad de la deuda determina a quién pertenece el cargo.
                -- Cada detalle de pago es único por cargo; no usar Pago.Total.
                SELECT dd.DetalleDeudaId, d.DeudaId, d.PuestoId,
                    pu.Codigo, dd.ConceptoNombre, dd.Importe, dd.Estado,
                    d.FechaGeneracion, dp.PagoId, pa.FechaPago,
                    dp.Importe AS ImportePagado, u.NombreUsuario
                FROM dbo.Deuda d
                INNER JOIN dbo.Propietario pr
                    ON d.PropietarioId = pr.PropietarioId
                INNER JOIN dbo.Puesto pu ON d.PuestoId = pu.PuestoId
                INNER JOIN dbo.DetalleDeuda dd ON d.DeudaId = dd.DeudaId
                LEFT JOIN dbo.DetallePago dp
                    ON dd.DetalleDeudaId = dp.DetalleDeudaId
                LEFT JOIN dbo.Pago pa ON dp.PagoId = pa.PagoId
                LEFT JOIN dbo.Usuario u ON pa.UsuarioId = u.UsuarioId
                WHERE pr.SocioId = @SocioId
                ORDER BY d.FechaGeneracion DESC, dd.DetalleDeudaId DESC;";

            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@SocioId", SqlDbType.Int).Value = socioId;

            await using var reader = await comando.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            var reporte = new ReporteDeudasSocioDto
            {
                SocioId = reader.GetInt32(0),
                Documento = reader.GetString(1),
                NombreSocio = reader.GetString(2),
                Activo = reader.GetBoolean(3)
            };

            await reader.NextResultAsync();
            while (await reader.ReadAsync())
            {
                reporte.Puestos.Add(new ReportePuestoSocioDto
                {
                    PuestoId = reader.GetInt32(0),
                    Codigo = reader.GetString(1),
                    Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Activo = reader.GetBoolean(3),
                    EsPropietarioActual = reader.GetBoolean(4)
                });
            }

            await reader.NextResultAsync();
            while (await reader.ReadAsync())
            {
                reporte.Cargos.Add(new ReporteCargoSocioDto
                {
                    DetalleDeudaId = reader.GetInt32(0),
                    DeudaId = reader.GetInt32(1),
                    PuestoId = reader.GetInt32(2),
                    CodigoPuesto = reader.GetString(3),
                    ConceptoNombre = reader.GetString(4),
                    Importe = reader.GetDecimal(5),
                    Estado = reader.GetString(6),
                    FechaGeneracionUtc = reader.GetDateTime(7),
                    PagoId = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                    FechaPagoUtc = reader.IsDBNull(9) ? null : reader.GetDateTime(9),
                    ImportePagado = reader.IsDBNull(10) ? null : reader.GetDecimal(10),
                    Cajero = reader.IsDBNull(11) ? null : reader.GetString(11)
                });
            }

            return reporte;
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
