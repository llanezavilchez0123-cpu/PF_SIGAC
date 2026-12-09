using Microsoft.Data.SqlClient;
using SIGAC.Web.Data;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;
using System.Data;

namespace SIGAC.Web.Repositories
{
    public class SocioRepository : ISocioRepository
    {
        private readonly ConexionBD _conexionBD;

        public SocioRepository(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        public async Task<List<Socio>> ListarAsync()
        {
            var socios = new List<Socio>();

            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
                SELECT SocioId, AsociacionId,
                       Documento, Nombres, Apellidos,
                       Telefono, Activo
                FROM dbo.Socio
                ORDER BY Apellidos, Nombres";

            using var comando =
                new SqlCommand(consulta, conexion);

            await using var reader =
                await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                socios.Add(new Socio
                {
                    SocioId = reader.GetInt32(0),
                    AsociacionId = reader.GetInt32(1),
                    Documento = reader.GetString(2),
                    Nombres = reader.GetString(3),
                    Apellidos = reader.GetString(4),
                    Telefono = reader.IsDBNull(5)
                        ? null
                        : reader.GetString(5),
                    Activo = reader.GetBoolean(6)
                });
            }

            return socios;
        }
        public async Task<bool> RegistrarAsync(Socio socio)
        {
            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            await using var transaccion =
                (SqlTransaction)await conexion.BeginTransactionAsync();

            try
            {
                string consulta = @"
            DECLARE @AsociacionId INT;

            SELECT @AsociacionId =
                CASE WHEN COUNT(*) = 1
                     THEN MIN(AsociacionId)
                     ELSE NULL END
            FROM dbo.Asociacion;

            IF @AsociacionId IS NULL
                THROW 50001,
                    'Debe existir una sola asociacion.',
                    1;

            INSERT INTO dbo.Socio
            (
                AsociacionId,
                Documento,
                Nombres,
                Apellidos,
                Telefono,
                Activo
            )
            VALUES
            (
                @AsociacionId,
                @Documento,
                @Nombres,
                @Apellidos,
                @Telefono,
                1
            );

            DECLARE @SocioId INT =
                CONVERT(INT, SCOPE_IDENTITY());

            INSERT INTO dbo.Propietario
            (
                AsociacionId,
                SocioId,
                Tipo
            )
            VALUES
            (
                @AsociacionId,
                @SocioId,
                'S'
            );

            SELECT @SocioId;";

                using var comando = new SqlCommand(
                    consulta,
                    conexion,
                    transaccion
                );

                comando.Parameters.Add(
                    "@Documento", SqlDbType.NVarChar, 20
                ).Value = socio.Documento;

                comando.Parameters.Add(
                    "@Nombres", SqlDbType.NVarChar, 120
                ).Value = socio.Nombres;

                comando.Parameters.Add(
                    "@Apellidos", SqlDbType.NVarChar, 120
                ).Value = socio.Apellidos;

                comando.Parameters.Add(
                    "@Telefono", SqlDbType.NVarChar, 20
                ).Value = (object?)socio.Telefono ?? DBNull.Value;

                var resultado = await comando.ExecuteScalarAsync();
                if (resultado is not int socioId)
                {
                    throw new InvalidOperationException(
                        "No se pudo obtener el identificador del socio.");
                }

                await transaccion.CommitAsync();

                socio.SocioId = socioId;
                return true;
            }
            catch (SqlException ex)
                when (ex.Number is 2601 or 2627)
            {
                await transaccion.RollbackAsync();

                return false;
            }
        }
        public async Task<Socio?> ObtenerPorIdAsync(int id)
        {
            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
        SELECT SocioId, AsociacionId,
               Documento, Nombres, Apellidos,
               Telefono, Activo
        FROM dbo.Socio
        WHERE SocioId = @SocioId";

            using var comando =
                new SqlCommand(consulta, conexion);

            comando.Parameters.Add(
                "@SocioId", SqlDbType.Int
            ).Value = id;

            await using var reader =
                await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Socio
                {
                    SocioId = reader.GetInt32(0),
                    AsociacionId = reader.GetInt32(1),
                    Documento = reader.GetString(2),
                    Nombres = reader.GetString(3),
                    Apellidos = reader.GetString(4),
                    Telefono = reader.IsDBNull(5)
                        ? null
                        : reader.GetString(5),
                    Activo = reader.GetBoolean(6)
                };
            }

            return null;
        }
        public async Task<bool> EditarAsync(Socio socio)
        {
            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
        UPDATE dbo.Socio
        SET Documento = @Documento,
            Nombres = @Nombres,
            Apellidos = @Apellidos,
            Telefono = @Telefono,
            Activo = @Activo
        WHERE SocioId = @SocioId";

            using var comando =
                new SqlCommand(consulta, conexion);

            comando.Parameters.Add(
                "@SocioId", SqlDbType.Int
            ).Value = socio.SocioId;

            comando.Parameters.Add(
                "@Documento", SqlDbType.NVarChar, 20
            ).Value = socio.Documento;

            comando.Parameters.Add(
                "@Nombres", SqlDbType.NVarChar, 120
            ).Value = socio.Nombres;

            comando.Parameters.Add(
                "@Apellidos", SqlDbType.NVarChar, 120
            ).Value = socio.Apellidos;

            comando.Parameters.Add(
                "@Telefono", SqlDbType.NVarChar, 20
            ).Value = (object?)socio.Telefono ?? DBNull.Value;

            comando.Parameters.Add(
                "@Activo", SqlDbType.Bit
            ).Value = socio.Activo;

            try
            {
                int filas = await comando.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
                when (ex.Number is 2601 or 2627)
            {
                throw new ArgumentException(
                    "Ya existe un socio con este documento.", ex);
            }
        }
    }
}
