using System;

namespace Salon_Rosa.Datos.Modelos
{
    public class Cliente : Persona
    {
        public int Cod_Cliente { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
