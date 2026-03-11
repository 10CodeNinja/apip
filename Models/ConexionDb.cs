using Microsoft.Data.SqlClient;

namespace backpp.Models
{
    public class ConexionDb
    {

        private static string _cadena;


        public ConexionDb(IConfiguration configuration)
        {
            _cadena = configuration.GetConnectionString("defaul");
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cadena);
        }
    }
}
