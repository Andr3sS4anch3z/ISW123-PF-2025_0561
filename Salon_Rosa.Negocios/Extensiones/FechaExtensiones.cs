using System;

namespace Salon_Rosa.Negocios
{
    public static class FechaExtensiones
    {
        // Regla 1: lunes a sábado, de 9:00 AM a 7:00 PM
        public static readonly TimeSpan Apertura = new TimeSpan(9, 0, 0);
        public static readonly TimeSpan Cierre = new TimeSpan(19, 0, 0);

        // Método de extensión: se usa como  inicio.EstaEnHorarioLaboral(fin)
        // La cita debe empezar y terminar el mismo día, dentro del horario, y no en domingo.
        public static bool EstaEnHorarioLaboral(this DateTime inicio, DateTime fin)
        {
            if (inicio.DayOfWeek == DayOfWeek.Sunday)
            {
                return false;
            }

            if (fin.Date != inicio.Date)
            {
                return false;
            }

            return inicio.TimeOfDay >= Apertura && fin.TimeOfDay <= Cierre;
        }
    }
}
