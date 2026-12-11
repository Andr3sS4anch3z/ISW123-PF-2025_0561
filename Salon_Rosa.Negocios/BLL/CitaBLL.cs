using System;
using System.Collections.Generic;
using System.Linq;
using Salon_Rosa.Datos;

namespace Salon_Rosa.Negocios
{
    public class CitaBLL
    {
        // Regla 5: la comisión es el 40 % del precio del servicio
        public const decimal PorcentajeComision = 0.40m;

        private readonly CitaDAL _citaDAL = new CitaDAL();
        private readonly ClienteDAL _clienteDAL = new ClienteDAL();
        private readonly EstilistaDAL _estilistaDAL = new EstilistaDAL();
        private readonly ServicioDAL _servicioDAL = new ServicioDAL();

        // Evento propio. Es static para que frmPrincipal se suscriba una sola vez
        // y reciba los avisos aunque cada formulario cree su propio CitaBLL.
        public static event EventHandler<CambioEstadoEventArgs>? EstadoCambiado;

        // ---------------------------------------------------------------
        // Agendar (reglas 1 y 3)
        // El formulario llena Cod_Cliente, Cod_Estilista, Cod_Servicio y FechaHoraInicio.
        // Aquí se calculan la hora de fin, el precio y el estado inicial.
        // ---------------------------------------------------------------
        public string Agendar(Cita c)
        {
            if (c.Cod_Cliente <= 0)
            {
                return "ERROR: Debe seleccionar un cliente.";
            }

            if (c.Cod_Estilista <= 0)
            {
                return "ERROR: Debe seleccionar un estilista.";
            }

            if (c.Cod_Servicio <= 0)
            {
                return "ERROR: Debe seleccionar un servicio.";
            }

            try
            {
                Cliente? cliente = _clienteDAL.ObtenerPorId(c.Cod_Cliente);
                Estilista? estilista = _estilistaDAL.ObtenerPorId(c.Cod_Estilista);
                Servicio? servicio = _servicioDAL.ObtenerPorId(c.Cod_Servicio);

                if (cliente == null)
                {
                    return "ERROR: El cliente no existe.";
                }

                if (estilista == null)
                {
                    return "ERROR: El estilista no existe.";
                }

                if (!estilista.Activo)
                {
                    return "ERROR: El estilista seleccionado está inactivo.";
                }

                if (servicio == null)
                {
                    return "ERROR: El servicio no existe.";
                }

                // Se quitan los segundos que pueda traer el control de hora
                DateTime inicio = new DateTime(
                    c.FechaHoraInicio.Year, c.FechaHoraInicio.Month, c.FechaHoraInicio.Day,
                    c.FechaHoraInicio.Hour, c.FechaHoraInicio.Minute, 0);
                DateTime fin = inicio.AddMinutes(servicio.DuracionMinutos);

                ValidarNoEsPasado(inicio);
                ValidarHorario(inicio, fin);
                ValidarChoque(c.Cod_Estilista, inicio, fin);

                c.FechaHoraInicio = inicio;
                c.FechaHoraFin = fin;
                c.Estado = EstadoCita.Pendiente;
                c.PrecioCobrado = servicio.Precio;
                c.Comision = null;

                bool ok = _citaDAL.Insertar(c);
                return ok
                    ? "OK: Cita agendada de " + inicio.ToString("h:mm tt") + " a " + fin.ToString("h:mm tt") + "."
                    : "ERROR: No se pudo guardar en la base de datos.";
            }
            catch (HorarioInvalidoException ex)
            {
                return "ERROR: " + ex.Message;
            }
            catch (CitaSolapadaException ex)
            {
                return "ERROR: " + ex.Message;
            }
            catch (Exception ex) when (ErroresBD.EsErrorDeBD(ex))
            {
                return "ERROR: No se pudo acceder a la base de datos.";
            }
        }

        private static void ValidarNoEsPasado(DateTime inicio)
        {
            if (inicio <= DateTime.Now)
            {
                throw new HorarioInvalidoException("No se puede agendar una cita en una fecha u hora que ya pasó.");
            }
        }

        private static void ValidarHorario(DateTime inicio, DateTime fin)
        {
            if (!inicio.EstaEnHorarioLaboral(fin))
            {
                throw new HorarioInvalidoException(
                    "El salón atiende de lunes a sábado, de 9:00 AM a 7:00 PM, " +
                    "y la cita debe terminar antes del cierre.");
            }
        }

        // Dos citas se cruzan si cada una empieza antes de que termine la otra
        private void ValidarChoque(int codEstilista, DateTime inicio, DateTime fin)
        {
            List<Cita> citasDelDia = _citaDAL.ObtenerPorEstilistaYDia(codEstilista, inicio);

            Cita? choque = citasDelDia.FirstOrDefault(otra =>
                inicio < otra.FechaHoraFin && otra.FechaHoraInicio < fin);

            if (choque != null)
            {
                throw new CitaSolapadaException(choque.FechaHoraInicio, choque.FechaHoraFin);
            }
        }

        // ---------------------------------------------------------------
        // Cambios de estado (reglas 4 y 5)
        // ---------------------------------------------------------------
        public string Confirmar(int codCita)
        {
            return CambiarEstado(codCita, EstadoCita.Confirmada);
        }

        // Regla 4: solo se puede cancelar una cita pendiente, y no tiene penalidad
        public string Cancelar(int codCita)
        {
            return CambiarEstado(codCita, EstadoCita.Cancelada);
        }

        public string Completar(int codCita)
        {
            return CambiarEstado(codCita, EstadoCita.Completada);
        }

        // Ciclo permitido: Pendiente -> Confirmada -> Completada, y Pendiente -> Cancelada.
        // Es público y estático para que los formularios activen o desactiven sus botones
        // con la misma regla que usa el negocio.
        public static bool TransicionPermitida(EstadoCita actual, EstadoCita nuevo)
        {
            return (actual, nuevo) switch
            {
                (EstadoCita.Pendiente, EstadoCita.Confirmada) => true,
                (EstadoCita.Pendiente, EstadoCita.Cancelada) => true,
                (EstadoCita.Confirmada, EstadoCita.Completada) => true,
                _ => false
            };
        }

        private static string MotivoRechazo(EstadoCita actual, EstadoCita nuevo)
        {
            return actual switch
            {
                EstadoCita.Completada => "La cita ya fue completada y no se puede modificar.",
                EstadoCita.Cancelada => "La cita está cancelada y no se puede modificar.",
                EstadoCita.Confirmada when nuevo == EstadoCita.Cancelada => "Solo se pueden cancelar las citas pendientes.",
                EstadoCita.Pendiente when nuevo == EstadoCita.Completada => "La cita debe confirmarse antes de completarse.",
                _ => "No se puede pasar una cita de " + actual + " a " + nuevo + "."
            };
        }

        private string CambiarEstado(int codCita, EstadoCita nuevo)
        {
            if (codCita <= 0)
            {
                return "ERROR: Debe seleccionar una cita.";
            }

            try
            {
                Cita? cita = _citaDAL.ObtenerPorId(codCita);
                if (cita == null)
                {
                    return "ERROR: La cita no existe.";
                }

                EstadoCita anterior = cita.Estado;

                if (!TransicionPermitida(anterior, nuevo))
                {
                    throw new CambioEstadoInvalidoException(anterior, nuevo, MotivoRechazo(anterior, nuevo));
                }

                bool ok;
                string mensajeOk;

                if (nuevo == EstadoCita.Completada)
                {
                    decimal comision = CalcularComision(cita.PrecioCobrado);
                    ok = _citaDAL.Completar(codCita, comision);
                    mensajeOk = "OK: Cita completada. Comisión del estilista: " + comision.ComoMoneda() + ".";
                }
                else
                {
                    ok = _citaDAL.CambiarEstado(codCita, nuevo);
                    mensajeOk = nuevo == EstadoCita.Confirmada
                        ? "OK: Cita confirmada."
                        : "OK: Cita cancelada.";
                }

                if (!ok)
                {
                    return "ERROR: No se pudo actualizar la cita.";
                }

                EstadoCambiado?.Invoke(this, new CambioEstadoEventArgs(codCita, anterior, nuevo));
                return mensajeOk;
            }
            catch (CambioEstadoInvalidoException ex)
            {
                return "ERROR: " + ex.Message;
            }
            catch (Exception ex) when (ErroresBD.EsErrorDeBD(ex))
            {
                return "ERROR: No se pudo acceder a la base de datos.";
            }
        }

        // Regla 5: 40 % del precio cobrado, redondeado a 2 decimales
        public decimal CalcularComision(decimal precioCobrado)
        {
            return Math.Round(precioCobrado * PorcentajeComision, 2);
        }

        // ---------------------------------------------------------------
        // Consultas
        // ---------------------------------------------------------------
        public Cita? ObtenerPorId(int codCita)
        {
            return _citaDAL.ObtenerPorId(codCita);
        }

        // Lista de frmCitas. estado = null significa "todos"; fecha = null significa "cualquier día".
        // El filtro es una lambda guardada en un delegado Func.
        public List<DetalleCita> ObtenerDetalle(EstadoCita? estado, DateTime? fecha)
        {
            List<DetalleCita> todas = _citaDAL.ObtenerDetalle();

            Func<DetalleCita, bool> filtro = d =>
                (estado == null || d.Estado == estado) &&
                (fecha == null || d.FechaHoraInicio.Date == fecha.Value.Date);

            return todas.Where(filtro).ToList();
        }
    }
}
