using System;

namespace Salon_Rosa.Datos.Modelos
{
    public class Cita
    {
        public int Cod_Cita { get; set; }
        public int Cod_Cliente { get; set; }
        public int Cod_Estilista { get; set; }
        public int Cod_Servicio { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public DateTime FechaHoraFin { get; set; }
        public EstadoCita Estado { get; set; } = EstadoCita.Pendiente;
        public decimal PrecioCobrado { get; set; }

        public decimal? Comision { get; set; }
    }
}
