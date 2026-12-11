using System;
using Salon_Rosa.Datos;

namespace Salon_Rosa.Negocios
{
    // Tramo de tiempo que ocupa una cita en la agenda de un estilista.
    // - IComparable<CitaProgramada>: se ordena por hora de inicio
    // - IIntervalo: sabe si se cruza con otro tramo
    public class CitaProgramada : IComparable<CitaProgramada>, IIntervalo
    {
        private DateTime _fin;

        public int Cod_Cita { get; }
        public DateTime Inicio { get; }

        // Propiedad con validación: el fin siempre debe ser posterior al inicio
        public DateTime Fin
        {
            get { return _fin; }
            set
            {
                if (value <= Inicio)
                {
                    throw new ArgumentException("La hora de fin debe ser posterior a la hora de inicio.");
                }
                _fin = value;
            }
        }

        public CitaProgramada(int codCita, DateTime inicio, DateTime fin)
        {
            Cod_Cita = codCita;
            Inicio = inicio;
            Fin = fin;
        }

        // Crea el tramo a partir de una cita que viene de la base de datos
        public CitaProgramada(Cita cita)
            : this(cita.Cod_Cita, cita.FechaHoraInicio, cita.FechaHoraFin)
        {
        }

        public int CompareTo(CitaProgramada otra)
        {
            if (otra == null)
            {
                return 1;
            }
            return Inicio.CompareTo(otra.Inicio);
        }

        // Dos tramos se cruzan si cada uno empieza antes de que termine el otro
        public bool SeCruzaCon(IIntervalo otro)
        {
            return Inicio < otro.Fin && otro.Inicio < Fin;
        }
    }
}
