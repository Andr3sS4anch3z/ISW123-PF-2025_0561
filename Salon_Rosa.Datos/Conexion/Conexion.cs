using System;
using System.IO;

namespace Salon_Rosa.Datos
{
    public static class ConexionBD
    {
        // El archivo SQLite vive junto al ejecutable
        public static string RutaBaseDatos { get; } =
            Path.Combine(AppContext.BaseDirectory, "SalonRosa.db");

        private static readonly object _candado = new object();
        private static bool _creada;

        // Crea un contexto nuevo; la base de datos y sus tablas se crean la primera vez
        public static SalonRosaContext ObtenerContexto()
        {
            var ctx = new SalonRosaContext();
            if (!_creada)
            {
                lock (_candado)
                {
                    if (!_creada)
                    {
                        ctx.Database.EnsureCreated();
                        _creada = true;
                    }
                }
            }
            return ctx;
        }

        public static bool ProbarConexion(out string mensaje)
        {
            try
            {
                using (var ctx = ObtenerContexto())
                {
                    if (ctx.Database.CanConnect())
                    {
                        mensaje = "Conexión exitosa a la base de datos " + RutaBaseDatos;
                        return true;
                    }
                    mensaje = "No se pudo conectar a la base de datos.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                mensaje = "No se pudo conectar: " + ex.Message;
                return false;
            }
        }
    }
}
