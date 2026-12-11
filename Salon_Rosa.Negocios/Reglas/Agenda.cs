using Salon_Rosa.Datos;
using System.Collections;
using System.Collections.Generic;

// Colección de las citas de un estilista, ordenadas por hora de inicio.
// Implementa IEnumerable<CitaProgramada>, así que se puede recorrer con foreach.
namespace Salon_Rosa.Negocios.Reglas
{
    public class Agenda : IEnumerable<CitaProgramada>
    {
        private readonly List<CitaProgramada> _citas = new List<CitaProgramada>();

        public Agenda(IEnumerable<Cita> citas)
        {
            foreach (Cita cita in citas)
            {
                _citas.Add(new CitaProgramada(cita));
            }

            _citas.Sort();   // usa CitaProgramada.CompareTo (IComparable)
        }

        public int Cantidad
        {
            get { return _citas.Count; }
        }

        // Devuelve el primer tramo que se cruza con el propuesto, o null si no hay choque
        public CitaProgramada BuscarChoque(IIntervalo propuesto)
        {
            foreach (CitaProgramada cita in _citas)
            {
                if (cita.SeCruzaCon(propuesto))
                {
                    return cita;
                }
            }
            return null;
        }

        public IEnumerator<CitaProgramada> GetEnumerator()
        {
            return _citas.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
    
}
