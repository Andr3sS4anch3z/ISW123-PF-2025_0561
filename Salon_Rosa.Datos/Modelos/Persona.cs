using System;
namespace Salon_Rosa.Datos.Modelos
{
    public abstract class Persona
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;

        public string NombreCompleto
        {
            get { return Nombre + " " + Apellido; }
        }
    }
}
