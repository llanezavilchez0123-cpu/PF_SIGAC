using System.Data;
using Microsoft.Data.SqlClient;
using SIGAC.Web.Data;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;

namespace SIGAC.Web.Repositories
{
    public class ConceptoCobroRepository : IConceptoCobroRepository
    {
        private readonly ConexionBD _conexionBD;

        public ConceptoCobroRepository(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        // LISTAR CONCEPTOS
        public async Task<List<ConceptoCobro>> ListarAsync()
        {
            var conceptos = new List<ConceptoCobro>();

            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
                SELECT ConceptoId, Nombre,
                       ImporteReferencial, Activo
                FROM dbo.ConceptoCobro
                ORDER BY Nombre";

            using var comando =
                new SqlCommand(consulta, conexion);

            await using var reader =
                await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                conceptos.Add(MapearConcepto(reader));
            }

            return conceptos;
        }

        // CONSULTAR POR ID
        public async Task<ConceptoCobro?> ObtenerPorIdAsync(int id)
        {
            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
                SELECT ConceptoId, Nombre,
                       ImporteReferencial, Activo
                FROM dbo.ConceptoCobro
                WHERE ConceptoId = @ConceptoId";

            using var comando =
                new SqlCommand(consulta, conexion);

            comando.Parameters.Add(
                "@ConceptoId", SqlDbType.Int
            ).Value = id;

            await using var reader =
                await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapearConcepto(reader);
            }

            return null;
        }

        // REGISTRAR CONCEPTO
        public async Task<bool> RegistrarAsync(
            ConceptoCobro concepto)
        {
            return await GuardarAsync(concepto, false);
        }

        // EDITAR CONCEPTO
        public async Task<bool> EditarAsync(
            ConceptoCobro concepto)
        {
            return await GuardarAsync(concepto, true);
        }

        // GUARDAR DATOS
        private async Task<bool> GuardarAsync(
            ConceptoCobro concepto, bool editar)
        {
            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = editar
                ? @"
                    UPDATE dbo.ConceptoCobro
                    SET Nombre = @Nombre,
                        ImporteReferencial = @Importe,
                        Activo = @Activo
                    WHERE ConceptoId = @ConceptoId"
                : @"
                    INSERT INTO dbo.ConceptoCobro
                    (Nombre, ImporteReferencial, Activo)
                    VALUES (@Nombre, @Importe, @Activo)";

            using var comando =
                new SqlCommand(consulta, conexion);

            comando.Parameters.Add(
                "@Nombre", SqlDbType.NVarChar, 100
            ).Value = concepto.Nombre;

            var parametroImporte =
                comando.Parameters.Add(
                    "@Importe", SqlDbType.Decimal);

            parametroImporte.Precision = 12;
            parametroImporte.Scale = 2;
            parametroImporte.Value =
                concepto.ImporteReferencial;

            comando.Parameters.Add(
                "@Activo", SqlDbType.Bit
            ).Value = concepto.Activo;

            if (editar)
            {
                comando.Parameters.Add(
                    "@ConceptoId", SqlDbType.Int
                ).Value = concepto.ConceptoId;
            }

            try
            {
                int filas =
                    await comando.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
                when (ex.Number is 2601 or 2627)
            {
                throw new ArgumentException(
                    "Ya existe un concepto con este nombre.", ex);
            }
        }

        // CONVERTIR REGISTRO SQL EN OBJETO C#
        private ConceptoCobro MapearConcepto(
            SqlDataReader reader)
        {
            return new ConceptoCobro
            {
                ConceptoId = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                ImporteReferencial = reader.GetDecimal(2),
                Activo = reader.GetBoolean(3)
            };
        }
    }
}