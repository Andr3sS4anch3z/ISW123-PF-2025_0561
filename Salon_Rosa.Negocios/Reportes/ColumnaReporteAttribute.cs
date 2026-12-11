using System;

namespace Salon_Rosa.Negocios
{
    // Atributo propio: marca qué propiedades salen en un reporte y cómo se muestran.
    // ReporteBLL lo lee con reflection.
    [AttributeUsage(AttributeTargets.Property)]
    public class ColumnaReporteAttribute : Attribute
    {
        public string Titulo { get; }
        public int Orden { get; }
        public int Ancho { get; }
        public bool AlinearDerecha { get; set; } = false;

        public ColumnaReporteAttribute(string titulo, int orden, int ancho)
        {
            Titulo = titulo;
            Orden = orden;
            Ancho = ancho;
        }
    }
}
