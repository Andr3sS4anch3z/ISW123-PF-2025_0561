using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Salon_Rosa.Datos
{
    public class ServicioDAL
    {
        public bool Insertar(Servicio s)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                db.Servicios.Add(s);
                return db.SaveChanges() > 0;
            }
        }

        public List<Servicio> ObtenerTodos()
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Servicios.AsNoTracking().OrderBy(s => s.Nombre).ToList();
            }
        }

        public Servicio? ObtenerPorId(int codServicio)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Servicios.AsNoTracking().FirstOrDefault(s => s.Cod_Servicio == codServicio);
            }
        }

        public List<Servicio> Buscar(string texto)
        {
            string patron = "%" + texto + "%";
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Servicios.AsNoTracking()
                    .Where(s => EF.Functions.Like(s.Nombre, patron))
                    .OrderBy(s => s.Nombre)
                    .ToList();
            }
        }

        // Al insertar se pasa codExcluir = 0; al actualizar, el código del servicio editado
        public bool ExisteNombre(string nombre, int codExcluir)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Servicios.Any(s => s.Nombre == nombre && s.Cod_Servicio != codExcluir);
            }
        }

        public bool Actualizar(Servicio s)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                var actual = db.Servicios.Find(s.Cod_Servicio);
                if (actual == null) return false;

                actual.Nombre = s.Nombre;
                actual.Precio = s.Precio;
                actual.DuracionMinutos = s.DuracionMinutos;
                db.SaveChanges();
                return true;
            }
        }

        // Falla con DbUpdateException (llave foránea) si el servicio ya se usó en alguna cita
        public bool Eliminar(int codServicio)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                var actual = db.Servicios.Find(codServicio);
                if (actual == null) return false;

                db.Servicios.Remove(actual);
                return db.SaveChanges() > 0;
            }
        }
    }
}
