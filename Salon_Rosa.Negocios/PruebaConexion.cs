using Salon_Rosa.Datos.Conexion;

namespace Salon_Rosa.Negocios
{
    public class ConexionBLL
    {
        public bool Probar(out string mensaje)
        {
            return ConexionBD.ProbarConexion(out mensaje);
        }
    }
}
