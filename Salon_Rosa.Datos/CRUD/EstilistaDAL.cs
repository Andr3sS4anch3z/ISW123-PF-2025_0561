using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Salon_Rosa.Datos
{
    // No tiene Eliminar: a un estilista no se le borra, se desactiva con Actualizar
    // (Activo = false), para conservar el historial de sus citas.
    public class EstilistaDAL
    {
        public bool Insertar(Estilista e)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                db.Estilistas.Add(e);
                return db.SaveChanges() > 0;
            }
        }

        public List<Estilista> ObtenerTodos()
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Estilistas.AsNoTracking()
                    .OrderBy(e => e.Nombre).ThenBy(e => e.Apellido)
                    .ToList();
            }
        }

        public Estilista? ObtenerPorId(int codEstilista)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Estilistas.AsNoTracking().FirstOrDefault(e => e.Cod_Estilista == codEstilista);
            }
        }

        public List<Estilista> Buscar(string texto)
        {
            string patron = "%" + texto + "%";
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Estilistas.AsNoTracking()
                    .Where(e => EF.Functions.Like(e.Nombre, patron) ||
                                EF.Functions.Like(e.Apellido, patron) ||
                                EF.Functions.Like(e.Telefono, patron))
                    .OrderBy(e => e.Nombre).ThenBy(e => e.Apellido)
                    .ToList();
            }
        }

        // Al insertar se pasa codExcluir = 0; al actualizar, el código del estilista editado
        public bool ExisteTelefono(string telefono, int codExcluir)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Estilistas.Any(e => e.Telefono == telefono && e.Cod_Estilista != codExcluir);
            }
        }

        public bool Actualizar(Estilista e)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                var actual = db.Estilistas.Find(e.Cod_Estilista);
                if (actual == null) return false;

                actual.Nombre = e.Nombre;
                actual.Apellido = e.Apellido;
                actual.Telefono = e.Telefono;
                actual.Activo = e.Activo;
                db.SaveChanges();
                return true;
            }
        }
    }
}
