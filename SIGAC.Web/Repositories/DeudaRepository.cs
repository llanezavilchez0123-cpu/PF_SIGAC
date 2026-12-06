using System.Data;
using SIGAC.Web.DTOs;
using Microsoft.Data.SqlClient;
using SIGAC.Web.Data;
using SIGAC.Web.Interfaces;

namespace SIGAC.Web.Repositories
{
    public class DeudaRepository : IDeudaRepository
    {
        private readonly ConexionBD _conexionBD;

        public DeudaRepository(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        // GENERAR DEUDA INDIVIDUAL
        public async Task<int> GenerarIndividualAsync(
            int puestoId,
            IReadOnlyCollection<int> conceptoIds,
            int usuarioId)
        {
            var ids = conceptoIds.Distinct().ToArray();

            if (puestoId <= 0 ||
                usuarioId <= 0 ||
                ids.Length == 0 ||
                ids.Length > 100 ||
                ids.Any(id => id <= 0))
            {
                throw new ArgumentException(
                    "Los datos para generar la deuda no son válidos.");
            }

            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            await using var transaccion =
                (SqlTransaction)await conexion.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var parametrosConceptos = ids
                    .Select((id, i) => $"@Concepto{i}")
                    .ToArray();

                string listaParametros =
                    string.Join(", ", parametrosConceptos);

                string consulta = $@"
                    DECLARE @PropietarioId INT;

                    SELECT @PropietarioId = PropietarioId
                    FROM dbo.Puesto
                    WHERE PuestoId = @PuestoId
                      AND Activo = 1;

                    IF @PropietarioId IS NULL
                        THROW 50010,
                            'El puesto no existe o esta inactivo.',
                            1;

                    IF NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.Usuario u
                        INNER JOIN dbo.Rol r
                            ON u.RolId = r.RolId
                        WHERE u.UsuarioId = @UsuarioId
                          AND u.Activo = 1
                          AND r.Nombre = 'Administrador'
                    )
                        THROW 50011,
                            'El usuario no esta autorizado.',
                            1;

                    IF
                    (
                        SELECT COUNT(*)
                        FROM dbo.ConceptoCobro
                        WHERE Activo = 1
                          AND ConceptoId IN ({listaParametros})
                    ) <> @CantidadConceptos
                        THROW 50012,
                            'Existen conceptos invalidos o inactivos.',
                            1;

                    INSERT INTO dbo.Deuda
                    (
                        PuestoId,
                        PropietarioId,
                        UsuarioId
                    )
                    VALUES
                    (
                        @PuestoId,
                        @PropietarioId,
                        @UsuarioId
                    );

                    DECLARE @DeudaId INT =
                        CONVERT(INT, SCOPE_IDENTITY());

                    INSERT INTO dbo.DetalleDeuda
                    (
                        DeudaId,
                        ConceptoId,
                        ConceptoNombre,
                        Importe,
                        Estado
                    )
                    SELECT
                        @DeudaId,
                        ConceptoId,
                        Nombre,
                        ImporteReferencial,
                        'PENDIENTE'
                    FROM dbo.ConceptoCobro
                    WHERE Activo = 1
                      AND ConceptoId IN ({listaParametros});

                    SELECT @DeudaId;";

                using var comando = new SqlCommand(
                    consulta,
                    conexion,
                    transaccion
                );

                comando.Parameters.Add(
                    "@PuestoId", SqlDbType.Int
                ).Value = puestoId;

                comando.Parameters.Add(
                    "@UsuarioId", SqlDbType.Int
                ).Value = usuarioId;

                comando.Parameters.Add(
                    "@CantidadConceptos", SqlDbType.Int
                ).Value = ids.Length;

                for (int i = 0; i < ids.Length; i++)
                {
                    comando.Parameters.Add(
                        parametrosConceptos[i],
                        SqlDbType.Int
                    ).Value = ids[i];
                }

                var resultado =
                    await comando.ExecuteScalarAsync();

                if (resultado is not int deudaId)
                {
                    throw new InvalidOperationException(
                        "No se pudo obtener el identificador de la deuda.");
                }

                await transaccion.CommitAsync();

                return deudaId;
            }
            catch (SqlException ex)
                when (ex.Number is 50010 or 50011 or 50012)
            {
                await transaccion.RollbackAsync();

                throw new ArgumentException(ex.Message, ex);
            }
        }
        // GENERAR DEUDAS MASIVAS
        public async Task<int> GenerarMasivaAsync(
            IReadOnlyCollection<int> conceptoIds,
            int usuarioId)
        {
            var ids = conceptoIds.Distinct().ToArray();

            if (usuarioId <= 0 ||
                ids.Length == 0 ||
                ids.Length > 100 ||
                ids.Any(id => id <= 0))
            {
                throw new ArgumentException(
                    "Los datos para la generación masiva no son válidos.");
            }

            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            await using var transaccion =
                (SqlTransaction)await conexion.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var parametrosConceptos = ids
                    .Select((id, i) => $"@Concepto{i}")
                    .ToArray();

                string listaParametros =
                    string.Join(", ", parametrosConceptos);

                string consulta = $@"

            IF NOT EXISTS
            (
                SELECT 1
                FROM dbo.Usuario u
                INNER JOIN dbo.Rol r
                    ON u.RolId = r.RolId
                WHERE u.UsuarioId = @UsuarioId
                  AND u.Activo = 1
                  AND r.Nombre = 'Administrador'
            )
                THROW 50011,
                    'El usuario no esta autorizado.', 1;

            IF
            (
                SELECT COUNT(*)
                FROM dbo.ConceptoCobro
                WHERE Activo = 1
                  AND ConceptoId IN ({listaParametros})
            ) <> @CantidadConceptos
                THROW 50012,
                    'Existen conceptos invalidos o inactivos.', 1;

            DECLARE @DeudasGeneradas TABLE
            (
                DeudaId INT PRIMARY KEY
            );

            INSERT INTO dbo.Deuda
            (
                PuestoId,
                PropietarioId,
                UsuarioId
            )
            OUTPUT INSERTED.DeudaId
                INTO @DeudasGeneradas(DeudaId)
            SELECT
                PuestoId,
                PropietarioId,
                @UsuarioId
            FROM dbo.Puesto
            WHERE Activo = 1;

            IF NOT EXISTS
            (
                SELECT 1 FROM @DeudasGeneradas
            )
                THROW 50013,
                    'No existen puestos activos.', 1;

            INSERT INTO dbo.DetalleDeuda
            (
                DeudaId,
                ConceptoId,
                ConceptoNombre,
                Importe,
                Estado
            )
            SELECT
                d.DeudaId,
                c.ConceptoId,
                c.Nombre,
                c.ImporteReferencial,
                'PENDIENTE'
            FROM @DeudasGeneradas d
            CROSS JOIN dbo.ConceptoCobro c
            WHERE c.Activo = 1
              AND c.ConceptoId IN ({listaParametros});

            SELECT COUNT(*)
            FROM @DeudasGeneradas;";

                using var comando = new SqlCommand(
                    consulta,
                    conexion,
                    transaccion
                );

                comando.Parameters.Add(
                    "@UsuarioId", SqlDbType.Int
                ).Value = usuarioId;

                comando.Parameters.Add(
                    "@CantidadConceptos", SqlDbType.Int
                ).Value = ids.Length;

                for (int i = 0; i < ids.Length; i++)
                {
                    comando.Parameters.Add(
                        parametrosConceptos[i],
                        SqlDbType.Int
                    ).Value = ids[i];
                }

                var resultado =
                    await comando.ExecuteScalarAsync();

                if (resultado is not int cantidadDeudas)
                {
                    throw new InvalidOperationException(
                        "No se pudo determinar la cantidad de deudas.");
                }

                await transaccion.CommitAsync();

                return cantidadDeudas;
            }
            catch (SqlException ex)
                when (ex.Number is 50011 or 50012 or 50013)
            {
                await transaccion.RollbackAsync();

                throw new ArgumentException(ex.Message, ex);
            }
        }
        // LISTAR Y CONSULTAR DEUDAS
        public async Task<List<DeudaListadoDto>> ListarAsync(
            string? busqueda = null,
            string? estado = null)
        {
            var lista = new List<DeudaListadoDto>();

            using var conexion = _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            const string sql = @"
        SELECT
            dd.DetalleDeudaId,
            d.DeudaId,
            d.PuestoId,
            d.PropietarioId,
            p.Codigo AS CodigoPuesto,

            CASE
                WHEN pr.Tipo = 'A'
                    THEN a.Nombre
                ELSE CONCAT(s.Nombres, ' ', s.Apellidos)
            END AS NombrePropietario,

            dd.ConceptoNombre,
            dd.Importe,
            dd.Estado,
            d.FechaGeneracion

        FROM dbo.DetalleDeuda dd

        INNER JOIN dbo.Deuda d
            ON dd.DeudaId = d.DeudaId

        INNER JOIN dbo.Puesto p
            ON d.PuestoId = p.PuestoId

        INNER JOIN dbo.Propietario pr
            ON d.PropietarioId = pr.PropietarioId

        INNER JOIN dbo.Asociacion a
            ON pr.AsociacionId = a.AsociacionId

        LEFT JOIN dbo.Socio s
            ON pr.SocioId = s.SocioId

        WHERE
            (
                @Estado IS NULL
                OR dd.Estado = @Estado
            )
            AND
            (
                @Busqueda IS NULL

                OR CHARINDEX(@Busqueda, p.Codigo) > 0

                OR CHARINDEX(
                    @Busqueda,
                    CASE
                        WHEN pr.Tipo = 'A'
                            THEN a.Nombre
                        ELSE CONCAT(s.Nombres, ' ', s.Apellidos)
                    END
                ) > 0
            )

        ORDER BY
            d.FechaGeneracion DESC,
            dd.DetalleDeudaId DESC;";

            using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add(
                "@Busqueda",
                SqlDbType.NVarChar,
                250
            ).Value = (object?)busqueda ?? DBNull.Value;

            comando.Parameters.Add(
                "@Estado",
                SqlDbType.VarChar,
                10
            ).Value = (object?)estado ?? DBNull.Value;

            using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new DeudaListadoDto
                {
                    DetalleDeudaId = reader.GetInt32(0),

                    DeudaId = reader.GetInt32(1),

                    PuestoId = reader.GetInt32(2),

                    PropietarioId = reader.GetInt32(3),

                    CodigoPuesto = reader.GetString(4),

                    NombrePropietario = reader.GetString(5),

                    ConceptoNombre = reader.GetString(6),

                    Importe = reader.GetDecimal(7),

                    Estado = reader.GetString(8),

                    FechaGeneracion = reader.GetDateTime(9)
                });
            }

            return lista;
        }
    }
}