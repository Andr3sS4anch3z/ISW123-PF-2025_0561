using Salon_Rosa.Datos;

namespace Salon_Rosa.Negocios
{
    // Fila del reporte de comisiones. Los atributos indican qué columnas salen,
    // en qué orden y con qué ancho (ReporteBLL los lee con reflection).
    public class FilaComision
    {
        [ColumnaReporte("Estilista", 1, 28)]
        public string Estilista { get; set; }

        [ColumnaReporte("Citas", 2, 8, AlinearDerecha = true)]
        public int CitasCompletadas { get; set; }

        [ColumnaReporte("Comisión", 3, 16, AlinearDerecha = true)]
        public decimal TotalComision { get; set; }

        // Se arma a partir del resultado del JOIN que devuelve la capa de datos
        public FilaComision(ComisionEstilista comision)
        {
            Estilista = comision.Estilista;
            CitasCompletadas = comision.CitasCompletadas;
            TotalComision = comision.TotalComision;
        }
    }
}
