using Microsoft.Data.SqlClient;
using SIGAC.Web.Data;
using SIGAC.Web.DTOs;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;
using System.Data;

namespace SIGAC.Web.Repositories
{
    public class PuestoRepository : IPuestoRepository
    {
        private readonly ConexionBD _conexionBD;

        public PuestoRepository(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        public async Task<List<PuestoListadoDto>> ListarAsync()
        {
            var puestos = new List<PuestoListadoDto>();

            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
                SELECT
                    pu.PuestoId,
                    pu.PropietarioId,
                    pu.Codigo,
                    pu.Descripcion,
                    CASE
                        WHEN p.Tipo = 'A' THEN a.Nombre
                        ELSE CONCAT(s.Nombres, ' ', s.Apellidos)
                    END AS NombrePropietario,
                    p.Tipo AS TipoPropietario,
                    pu.Activo
                FROM dbo.Puesto pu
                INNER JOIN dbo.Propietario p
                    ON pu.PropietarioId = p.PropietarioId
                INNER JOIN dbo.Asociacion a
                    ON p.AsociacionId = a.AsociacionId
                LEFT JOIN dbo.Socio s
                    ON p.SocioId = s.SocioId
                ORDER BY pu.Codigo";

            using var comando =
                new SqlCommand(consulta, conexion);

            await using var reader =
                await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                puestos.Add(new PuestoListadoDto
                {
                    PuestoId = reader.GetInt32(0),
                    PropietarioId = reader.GetInt32(1),
                    Codigo = reader.GetString(2),
                    Descripcion = reader.IsDBNull(3)
                        ? null
                        : reader.GetString(3),
                    NombrePropietario = reader.GetString(4),
                    TipoPropietario = reader.GetString(5),
                    Activo = reader.GetBoolean(6)
                });
            }

            return puestos;
        }
        public async Task<List<PropietarioOpcionDto>>
    ListarPropietariosAsync()
        {
            var propietarios = new List<PropietarioOpcionDto>();

            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
        SELECT
            p.PropietarioId,
            CASE
                WHEN p.Tipo = 'A' THEN a.Nombre
                ELSE CONCAT(s.Nombres, ' ', s.Apellidos)
            END AS Nombre,
            p.Tipo
        FROM dbo.Propietario p
        INNER JOIN dbo.Asociacion a
            ON p.AsociacionId = a.AsociacionId
        LEFT JOIN dbo.Socio s
            ON p.SocioId = s.SocioId
        WHERE p.Tipo = 'A' OR s.Activo = 1
        ORDER BY p.Tipo, Nombre";

            using var comando =
                new SqlCommand(consulta, conexion);

            await using var reader =
                await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                propietarios.Add(new PropietarioOpcionDto
                {
                    PropietarioId = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Tipo = reader.GetString(2)
                });
            }

            return propietarios;
        }
        public async Task<bool> RegistrarAsync(Puesto puesto)
        {
            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
        INSERT INTO dbo.Puesto
        (
            PropietarioId,
            Codigo,
            Descripcion,
            Activo
        )
        OUTPUT INSERTED.PuestoId
        SELECT
            p.PropietarioId,
            @Codigo,
            @Descripcion,
            1
        FROM dbo.Propietario p
        LEFT JOIN dbo.Socio s
            ON p.SocioId = s.SocioId
        WHERE p.PropietarioId = @PropietarioId
          AND (p.Tipo = 'A' OR s.Activo = 1);";

            using var comando =
                new SqlCommand(consulta, conexion);

            comando.Parameters.Add(
                "@PropietarioId", SqlDbType.Int
            ).Value = puesto.PropietarioId;

            comando.Parameters.Add(
                "@Codigo", SqlDbType.NVarChar, 20
            ).Value = puesto.Codigo;

            comando.Parameters.Add(
                "@Descripcion", SqlDbType.NVarChar, 150
            ).Value = (object?)puesto.Descripcion ?? DBNull.Value;

            try
            {
                var resultado = await comando.ExecuteScalarAsync();
                if (resultado is not int puestoId)
                {
                    return false;
                }

                puesto.PuestoId = puestoId;
                return true;
            }
            catch (SqlException ex)
                when (ex.Number is 2601 or 2627)
            {
                throw new ArgumentException(
                    "Ya existe un puesto con este código.", ex);
            }
        }
        public async Task<PuestoListadoDto?> ObtenerPorIdAsync(int id)
        {
            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
        SELECT
            pu.PuestoId,
            pu.PropietarioId,
            pu.Codigo,
            pu.Descripcion,
            CASE
                WHEN p.Tipo = 'A' THEN a.Nombre
                ELSE CONCAT(s.Nombres, ' ', s.Apellidos)
            END AS NombrePropietario,
            p.Tipo AS TipoPropietario,
            pu.Activo
        FROM dbo.Puesto pu
        INNER JOIN dbo.Propietario p
            ON pu.PropietarioId = p.PropietarioId
        INNER JOIN dbo.Asociacion a
            ON p.AsociacionId = a.AsociacionId
        LEFT JOIN dbo.Socio s
            ON p.SocioId = s.SocioId
        WHERE pu.PuestoId = @PuestoId";

            using var comando =
                new SqlCommand(consulta, conexion);

            comando.Parameters.Add(
                "@PuestoId", SqlDbType.Int
            ).Value = id;

            await using var reader =
                await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new PuestoListadoDto
                {
                    PuestoId = reader.GetInt32(0),
                    PropietarioId = reader.GetInt32(1),
                    Codigo = reader.GetString(2),
                    Descripcion = reader.IsDBNull(3)
                        ? null
                        : reader.GetString(3),
                    NombrePropietario = reader.GetString(4),
                    TipoPropietario = reader.GetString(5),
                    Activo = reader.GetBoolean(6)
                };
            }

            return null;
        }
        public async Task<bool> EditarAsync(Puesto puesto)
        {
            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
        UPDATE pu
        SET PropietarioId = p.PropietarioId,
            Codigo = @Codigo,
            Descripcion = @Descripcion,
            Activo = @Activo
        FROM dbo.Puesto pu
        INNER JOIN dbo.Propietario p
            ON p.PropietarioId = @PropietarioId
        LEFT JOIN dbo.Socio s
            ON p.SocioId = s.SocioId
        WHERE pu.PuestoId = @PuestoId
          AND
          (
              p.Tipo = 'A'
              OR s.Activo = 1
              OR p.PropietarioId = pu.PropietarioId
          );";

            using var comando =
                new SqlCommand(consulta, conexion);

            comando.Parameters.Add(
                "@PuestoId", SqlDbType.Int
            ).Value = puesto.PuestoId;

            comando.Parameters.Add(
                "@PropietarioId", SqlDbType.Int
            ).Value = puesto.PropietarioId;

            comando.Parameters.Add(
                "@Codigo", SqlDbType.NVarChar, 20
            ).Value = puesto.Codigo;

            comando.Parameters.Add(
                "@Descripcion", SqlDbType.NVarChar, 150
            ).Value = (object?)puesto.Descripcion ?? DBNull.Value;

            comando.Parameters.Add(
                "@Activo", SqlDbType.Bit
            ).Value = puesto.Activo;

            try
            {
                int filas = await comando.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
                when (ex.Number is 2601 or 2627)
            {
                throw new ArgumentException(
                    "Ya existe un puesto con este código.", ex);
            }
        }
    }
}
