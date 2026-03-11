using backpp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace backpp.Controllers
{
    public class BancoController : ControllerBase
    {
        private readonly ConexionDb _conexion;

        public BancoController(ConexionDb conexionDb)
        {
            _conexion = conexionDb;
        }
        

        [HttpGet("ObtenerClientePorIdentificacion")]
        public IActionResult ObtenerClientePorIdentificacion([FromQuery] string identificacion)
        {
            try
            {
                using (SqlConnection con = _conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("ObtenerClientePorIdentificacion", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Identificacion", identificacion);

                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        ClienteCuenta cuentaCliente = new ClienteCuenta();

                        cuentaCliente.ClienteId = Convert.ToInt32(reader["ClienteId"]);
                        cuentaCliente.Identificacion = reader["Identificacion"].ToString();
                        cuentaCliente.Nombres = reader["Nombres"].ToString();
                        cuentaCliente.Apellidos = reader["Apellidos"].ToString();
                        cuentaCliente.Correo = reader["Correo"].ToString();
                        cuentaCliente.Telefono = reader["Telefono"].ToString();
                        cuentaCliente.CuentaId = Convert.ToInt32(reader["CuentaId"]);
                        cuentaCliente.NumeroCuenta = reader["NumeroCuenta"].ToString();
                        cuentaCliente.Saldo = Convert.ToDecimal(reader["Saldo"]);

                        return Ok(cuentaCliente);
                    }

                    return BadRequest();
                }
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }


    }
}
