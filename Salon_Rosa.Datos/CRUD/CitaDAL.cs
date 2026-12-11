using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Salon_Rosa.Datos
{
    public class CitaDAL
    {
        public bool Insertar(Cita c)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                c.Comision = null;
                db.Citas.Add(c);
                return db.SaveChanges() > 0;
            }
        }

        public List<Cita> ObtenerTodos()
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Citas.AsNoTracking().OrderBy(c => c.FechaHoraInicio).ToList();
            }
        }

        public Cita? ObtenerPorId(int codCita)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Citas.AsNoTracking().FirstOrDefault(c => c.Cod_Cita == codCita);
            }
        }

        // Citas activas (no canceladas) de un estilista en un día.
        // La capa de negocios las usa para detectar choques de horario (regla 3).
        public List<Cita> ObtenerPorEstilistaYDia(int codEstilista, DateTime fecha)
        {
            DateTime dia = fecha.Date;
            DateTime diaSiguiente = dia.AddDays(1);

            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Citas.AsNoTracking()
                    .Where(c => c.Cod_Estilista == codEstilista
                             && c.Estado != EstadoCita.Cancelada
                             && c.FechaHoraInicio >= dia
                             && c.FechaHoraInicio < diaSiguiente)
                    .OrderBy(c => c.FechaHoraInicio)
                    .ToList();
            }
        }

        // JOIN de CITA con CLIENTE, ESTILISTA y SERVICIO: llena la lista de frmCitas
        public List<DetalleCita> ObtenerDetalle()
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                var filas = (from c in db.Citas.AsNoTracking()
                             join cl in db.Clientes on c.Cod_Cliente equals cl.Cod_Cliente
                             join e in db.Estilistas on c.Cod_Estilista equals e.Cod_Estilista
                             join s in db.Servicios on c.Cod_Servicio equals s.Cod_Servicio
                             orderby c.FechaHoraInicio
                             select new
                             {
                                 c.Cod_Cita,
                                 Cliente = cl.Nombre + " " + cl.Apellido,
                                 Estilista = e.Nombre + " " + e.Apellido,
                                 Servicio = s.Nombre,
                                 c.FechaHoraInicio,
                                 c.FechaHoraFin,
                                 c.Estado,
                                 c.PrecioCobrado,
                                 c.Comision
                             }).ToList();

                return filas.Select(f => new DetalleCita(
                    f.Cod_Cita, f.Cliente, f.Estilista, f.Servicio,
                    f.FechaHoraInicio, f.FechaHoraFin, f.Estado,
                    f.PrecioCobrado, f.Comision)).ToList();
            }
        }

        // Comisiones de las citas completadas entre dos fechas (inclusive).
        // SQLite no suma decimales, así que se agrupa en memoria.
        public List<ComisionEstilista> ObtenerComisiones(DateTime desde, DateTime hasta)
        {
            DateTime ini = desde.Date;
            DateTime fin = hasta.Date.AddDays(1);

            using (var db = ConexionBD.ObtenerContexto())
            {
                var filas = (from c in db.Citas.AsNoTracking()
                             join e in db.Estilistas on c.Cod_Estilista equals e.Cod_Estilista
                             where c.Estado == EstadoCita.Completada
                                && c.FechaHoraInicio >= ini
                                && c.FechaHoraInicio < fin
                             select new { e.Cod_Estilista, e.Nombre, e.Apellido, c.Comision }).ToList();

                return filas
                    .GroupBy(f => new { f.Cod_Estilista, f.Nombre, f.Apellido })
                    .Select(g => new ComisionEstilista(
                        g.Key.Cod_Estilista,
                        g.Key.Nombre + " " + g.Key.Apellido,
                        g.Count(),
                        g.Sum(x => x.Comision ?? 0m)))
                    .OrderBy(x => x.Estilista)
                    .ToList();
            }
        }

        // Para Confirmada y Cancelada. Para Completada se usa Completar,
        // porque una cita completada debe tener comisión.
        public bool CambiarEstado(int codCita, EstadoCita nuevoEstado)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                var cita = db.Citas.Find(codCita);
                if (cita == null) return false;

                cita.Estado = nuevoEstado;
                db.SaveChanges();
                return true;
            }
        }

        // Pasa la cita a Completada y guarda su comisión en la misma operación (regla 5)
        public bool Completar(int codCita, decimal comision)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                var cita = db.Citas.Find(codCita);
                if (cita == null) return false;

                cita.Estado = EstadoCita.Completada;
                cita.Comision = comision;
                db.SaveChanges();
                return true;
            }
        }
    }
}
