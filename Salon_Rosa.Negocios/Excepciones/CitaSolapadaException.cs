using System;

namespace Salon_Rosa.Negocios
{
    // Se lanza cuando el estilista ya tiene una cita que se cruza (regla 3)
    public class CitaSolapadaException : Exception
    {
        public DateTime InicioExistente { get; }
        public DateTime FinExistente { get; }

        public CitaSolapadaException(DateTime inicioExistente, DateTime finExistente)
            : base("El estilista ya tiene una cita de " + inicioExistente.ToString("h:mm tt") +
                   " a " + finExistente.ToString("h:mm tt") + " ese día.")
        {
            InicioExistente = inicioExistente;
            FinExistente = finExistente;
        }
    }
}
