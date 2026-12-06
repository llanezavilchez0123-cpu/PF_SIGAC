using System.Data;
using Microsoft.Data.SqlClient;
using SIGAC.Web.Data;
using SIGAC.Web.Interfaces;

namespace SIGAC.Web.Repositories
{
    public class PagoRepository : IPagoRepository
    {
        private readonly ConexionBD _conexionBD;

        public PagoRepository(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        // REGISTRAR PAGO COMPLETO
        public async Task<int> RegistrarAsync(
            IReadOnlyCollection<int> detalleDeudaIds,
            int usuarioId)
        {
            var ids = detalleDeudaIds
                .Distinct()
                .ToArray();

            if (ids.Length == 0 ||
                ids.Length > 100 ||
                ids.Any(id => id <= 0))
            {
                throw new ArgumentException(
                    "La selección de cargos no es válida.");
            }

            using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            using var transaccion =
                conexion.BeginTransaction(
                    IsolationLevel.ReadCommitted);

            var parametros = ids
                .Select((id, i) => $"@Detalle{i}")
                .ToArray();

            var listaParametros =
                string.Join(", ", parametros);

            string sql = $@"

                SET XACT_ABORT ON;

                -- VALIDAR USUARIO CAJERO
                IF NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Usuario u WITH (HOLDLOCK)

                    INNER JOIN dbo.Rol r WITH (HOLDLOCK)
                        ON u.RolId = r.RolId

                    WHERE u.UsuarioId = @UsuarioId
                        AND u.Activo = 1
                        AND r.Nombre = 'Cajero'
                )
                BEGIN
                    THROW 50021,
                        'El usuario no está autorizado para registrar pagos.',
                        1;
                END;

                -- ALMACENAR LOS CARGOS PROCESADOS
                DECLARE @Cargos TABLE
                (
                    DetalleDeudaId INT PRIMARY KEY,
                    Importe DECIMAL(12,2) NOT NULL
                );

                -- ACTUALIZAR ÚNICAMENTE CARGOS PENDIENTES
                UPDATE dbo.DetalleDeuda
                SET Estado = 'PAGADO'

                OUTPUT
                    INSERTED.DetalleDeudaId,
                    INSERTED.Importe

                INTO @Cargos
                (
                    DetalleDeudaId,
                    Importe
                )

                WHERE DetalleDeudaId IN ({listaParametros})
                    AND Estado = 'PENDIENTE';

                -- COMPROBAR QUE TODOS FUERON PROCESADOS
                IF
                (
                    SELECT COUNT(*)
                    FROM @Cargos
                ) <> @Cantidad
                BEGIN
                    THROW 50022,
                        'Uno o más cargos no existen o ya fueron pagados.',
                        1;
                END;

                -- CALCULAR TOTAL DESDE SQL SERVER
                DECLARE @Total DECIMAL(38,2);

                SELECT @Total = SUM(Importe)
                FROM @Cargos;

                IF @Total IS NULL
                    OR @Total <= 0
                    OR @Total > 9999999999.99
                BEGIN
                    THROW 50023,
                        'El importe total del pago no es válido.',
                        1;
                END;

                -- REGISTRAR CABECERA DEL PAGO
                INSERT INTO dbo.Pago
                (
                    UsuarioId,
                    Total
                )
                VALUES
                (
                    @UsuarioId,
                    @Total
                );

                DECLARE @PagoId INT =
                    CONVERT(INT, SCOPE_IDENTITY());

                -- REGISTRAR DETALLES DEL PAGO
                INSERT INTO dbo.DetallePago
                (
                    PagoId,
                    DetalleDeudaId,
                    Importe
                )
                SELECT
                    @PagoId,
                    DetalleDeudaId,
                    Importe
                FROM @Cargos;

                -- DEVOLVER IDENTIFICADOR
                SELECT @PagoId;
            ";

            using var comando =
                new SqlCommand(
                    sql,
                    conexion,
                    transaccion);

            comando.Parameters.Add(
                "@UsuarioId",
                SqlDbType.Int
            ).Value = usuarioId;

            comando.Parameters.Add(
                "@Cantidad",
                SqlDbType.Int
            ).Value = ids.Length;

            for (int i = 0; i < ids.Length; i++)
            {
                comando.Parameters.Add(
                    parametros[i],
                    SqlDbType.Int
                ).Value = ids[i];
            }

            try
            {
                var resultado =
                    await comando.ExecuteScalarAsync();

                if (resultado is not int pagoId)
                {
                    throw new InvalidOperationException(
                        "No se pudo recuperar el pago registrado.");
                }

                await transaccion.CommitAsync();

                return pagoId;
            }
            catch (SqlException ex)
                when (ex.Number >= 50021 &&
                      ex.Number <= 50023)
            {
                throw new ArgumentException(
                    ex.Message,
                    ex);
            }
            catch (SqlException ex)
                when (ex.Number == 2601 ||
                      ex.Number == 2627)
            {
                throw new ArgumentException(
                    "Uno de los cargos ya tiene un pago registrado.",
                    ex);
            }
            catch (SqlException ex)
                when (ex.Number == 1205)
            {
                throw new ArgumentException(
                    "Otro usuario está procesando una operación. " +
                    "Actualice la información e inténtelo nuevamente.",
                    ex);
            }
        }
    }
}