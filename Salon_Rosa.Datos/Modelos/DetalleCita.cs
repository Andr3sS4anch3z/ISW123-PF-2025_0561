using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salon_Rosa.Datos.Modelos
{
    public record class DetalleCita(int Cod_Cita,
        string Cliente,
        string Estilista,
        string Servicio,
        DateTime FechaHoraInicio,
        DateTime FechaHoraFin,
        EstadoCita Estado,
        decimal PrecioCobrado,
        decimal? Comision);
}
