using System.Data;
using Microsoft.Data.SqlClient;
using SIGAC.Web.Data;
using SIGAC.Web.DTOs;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;

namespace SIGAC.Web.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ConexionBD _conexionBD;

        public UsuarioRepository(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        // BUSCAR USUARIO POR NOMBRE
        public async Task<UsuarioAccesoDto?>
            ObtenerPorNombreAsync(string nombreUsuario)
        {
            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
                SELECT
                    u.UsuarioId,
                    u.RolId,
                    u.NombreUsuario,
                    u.ClaveHash,
                    u.Activo,
                    r.Nombre AS NombreRol
                FROM dbo.Usuario u
                INNER JOIN dbo.Rol r
                    ON u.RolId = r.RolId
                WHERE u.NombreUsuario = @NombreUsuario";

            using var comando =
                new SqlCommand(consulta, conexion);

            comando.Parameters.Add(
                "@NombreUsuario", SqlDbType.NVarChar, 80
            ).Value = nombreUsuario;

            await using var reader =
                await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new UsuarioAccesoDto
                {
                    Usuario = new Usuario
                    {
                        UsuarioId = reader.GetInt32(0),
                        RolId = reader.GetInt32(1),
                        NombreUsuario = reader.GetString(2),
                        ClaveHash = reader.GetString(3),
                        Activo = reader.GetBoolean(4)
                    },

                    NombreRol = reader.GetString(5)
                };
            }

            return null;
        }

        // CREAR USUARIO INICIAL
        public async Task<bool> CrearSiNoExisteAsync(
            string nombreUsuario,
            string claveHash,
            string nombreRol)
        {
            await using var conexion =
                _conexionBD.ObtenerConexion();

            await conexion.OpenAsync();

            string consulta = @"
                INSERT INTO dbo.Usuario
                (
                    RolId,
                    NombreUsuario,
                    ClaveHash,
                    Activo
                )
                SELECT
                    r.RolId,
                    @NombreUsuario,
                    @ClaveHash,
                    1
                FROM dbo.Rol r
                WHERE r.Nombre = @NombreRol
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM dbo.Usuario u
                          WITH (UPDLOCK, HOLDLOCK)
                      WHERE u.NombreUsuario = @NombreUsuario
                  );";

            using var comando =
                new SqlCommand(consulta, conexion);

            comando.Parameters.Add(
                "@NombreUsuario", SqlDbType.NVarChar, 80
            ).Value = nombreUsuario;

            comando.Parameters.Add(
                "@ClaveHash", SqlDbType.NVarChar, 500
            ).Value = claveHash;

            comando.Parameters.Add(
                "@NombreRol", SqlDbType.NVarChar, 30
            ).Value = nombreRol;

            int filas = await comando.ExecuteNonQueryAsync();

            return filas > 0;
        }
    }
}