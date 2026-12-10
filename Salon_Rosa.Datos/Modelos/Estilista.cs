using System;

namespace Salon_Rosa.Datos
{
    public class Estilista : Persona
    {
        public int Cod_Estilista { get; set; }
        public bool Activo { get; set; } = true;
    }
}
