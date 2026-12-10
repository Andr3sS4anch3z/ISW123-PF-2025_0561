using System;
using Salon_Rosa.Datos;

namespace Salon_Rosa.Negocios
{
    // Se lanza cuando una cita intenta un cambio de estado que el ciclo no permite (regla 4)
    public class CambioEstadoInvalidoException : Exception
    {
        public EstadoCita EstadoActual { get; }
        public EstadoCita EstadoNuevo { get; }

        public CambioEstadoInvalidoException(EstadoCita actual, EstadoCita nuevo, string motivo)
            : base(motivo)
        {
            EstadoActual = actual;
            EstadoNuevo = nuevo;
        }
    }
}
