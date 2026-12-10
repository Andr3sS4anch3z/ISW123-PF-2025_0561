using System;

namespace Salon_Rosa.Negocios
{
    public class HorarioInvalidoException : Exception
    {
        public HorarioInvalidoException(string mensaje) : base(mensaje)
        {

        }
    }
}
