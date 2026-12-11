using Salon_Rosa.Datos;
using Salon_Rosa.Negocios.BLL;
using System;
using System.IO;

namespace Salon_Rosa.Negocios
{
    // Suscriptor 2 del evento CitaBLL.EstadoCambiado:
    // guarda en un archivo de texto solo las citas completadas o canceladas.
    public class RegistroCitas
    {
        private static readonly string Ruta =
            Path.Combine(AppContext.BaseDirectory, "avisos_citas.log");

        private static bool _iniciado = false;

        // Se llama una sola vez al abrir el programa (en frmPrincipal)
        public static void Iniciar()
        {
            if (_iniciado)
            {
                return;
            }
            _iniciado = true;

            // La lambda filtra qué avisos interesan
            CitaBLL.EstadoCambiado += (sender, e) =>
            {
                if (e.EstadoNuevo == EstadoCita.Completada || e.EstadoNuevo == EstadoCita.Cancelada)
                {
                    Escribir(e.Mensaje);
                }
            };
        }

        private static void Escribir(string linea)
        {
            try
            {
                File.AppendAllText(Ruta, linea + Environment.NewLine);
            }
            catch (IOException)
            {
                // Si no se puede escribir el log, la cita ya quedó guardada: no se interrumpe nada.
            }
            catch (UnauthorizedAccessException)
            {
                // Igual que arriba.
            }
        }
    }
}
