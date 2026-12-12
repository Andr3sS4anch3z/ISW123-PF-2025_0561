using Microsoft.Data.SqlClient;
using System;

namespace Salon_Rosa.Datos
{
    public static class ConexionBD
    {
        private const string CadenaConexion =
            "Server=(localdb)\\MSSQLLocalDB;Database=SalonRosa;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            var con = new SqlConnection(CadenaConexion);
            con.Open();
            return con;
        }

        public static bool ProbarConexion(out string mensaje)
        {
            try
            {
                using (var con = ObtenerConexion())
                {
                    mensaje = "Conexión exitosa a la base de datos " + con.Database;
                    return true;
                }
            }
            catch (SqlException ex)
            {
                mensaje = "No se pudo conectar: " + ex.Message;
                return false;
            }
        }
    }
}
