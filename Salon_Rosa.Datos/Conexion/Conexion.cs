using Microsoft.Data.SqlClient;
using System;

namespace Salon_Rosa.Datos.Conexion
{
    public static class ConexionBD
    {
        private const string CadenaConexion =
            "Server=(localdb)\\MSSQLLocalDB;Database=SalonRosa;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(CadenaConexion);
        }

        public static bool ProbarConexion(out string mensaje)
        {
            try
            {
                using (SqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    mensaje = "Conexión exitosa a la base de datos " + conexion.Database;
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
