using Microsoft.Data.SqlClient;

namespace SIGAC.Web.Data
{
    public class ConexionBD
    {
        private readonly string _cadenaConexion;

        public ConexionBD(IConfiguration configuration)
        {
            _cadenaConexion = configuration
                .GetConnectionString("SigacConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión.");
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }
    }
}