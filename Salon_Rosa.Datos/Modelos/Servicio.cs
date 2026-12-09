using System;

namespace Salon_Rosa.Datos.Modelos
{
    public class Servicio
    {
        public int Cod_Servicio { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int DuracionMinutos { get; set; }
    }
}
