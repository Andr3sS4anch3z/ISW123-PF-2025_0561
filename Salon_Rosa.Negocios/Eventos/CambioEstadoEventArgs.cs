using System;
using Salon_Rosa.Datos;

namespace Salon_Rosa.Negocios
{
    // Datos que viajan con el evento CitaBLL.EstadoCambiado
    public class CambioEstadoEventArgs
    {
        public int Cod_Cita { get; }
        public EstadoCita EstadoAnterior { get; }
        public EstadoCita EstadoNuevo { get; }
        public DateTime Fecha { get; }

        public string Mensaje
        {
            get
            {
                return "[" + Fecha.ToString("h:mm tt") + "] Cita #" + Cod_Cita +
                       " pasó de " + EstadoAnterior + " a " + EstadoNuevo;
            }
        }

        public CambioEstadoEventArgs(int codCita, EstadoCita anterior, EstadoCita nuevo)
        {
            Cod_Cita = codCita;
            EstadoAnterior = anterior;
            EstadoNuevo = nuevo;
            Fecha = DateTime.Now;
        }
    }
}
