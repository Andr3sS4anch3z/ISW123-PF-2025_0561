using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Salon_Rosa.Datos
{
    public class ClienteDAL
    {
        public bool Insertar(Cliente c)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                c.FechaRegistro = DateTime.Now;
                db.Clientes.Add(c);
                return db.SaveChanges() > 0;
            }
        }

        public List<Cliente> ObtenerTodos()
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Clientes.AsNoTracking()
                    .OrderBy(c => c.Nombre).ThenBy(c => c.Apellido)
                    .ToList();
            }
        }

        public Cliente? ObtenerPorId(int codCliente)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Clientes.AsNoTracking().FirstOrDefault(c => c.Cod_Cliente == codCliente);
            }
        }

        // Busca por nombre, apellido o teléfono (LIKE de SQLite ignora mayúsculas ASCII)
        public List<Cliente> Buscar(string texto)
        {
            string patron = "%" + texto + "%";
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Clientes.AsNoTracking()
                    .Where(c => EF.Functions.Like(c.Nombre, patron) ||
                                EF.Functions.Like(c.Apellido, patron) ||
                                EF.Functions.Like(c.Telefono, patron))
                    .OrderBy(c => c.Nombre).ThenBy(c => c.Apellido)
                    .ToList();
            }
        }

        // Al insertar se pasa codExcluir = 0; al actualizar, el código del cliente editado.
        public bool ExisteTelefono(string telefono, int codExcluir)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                return db.Clientes.Any(c => c.Telefono == telefono && c.Cod_Cliente != codExcluir);
            }
        }

        public bool Actualizar(Cliente c)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                var actual = db.Clientes.Find(c.Cod_Cliente);
                if (actual == null) return false;

                actual.Nombre = c.Nombre;
                actual.Apellido = c.Apellido;
                actual.Telefono = c.Telefono;
                db.SaveChanges();
                return true;
            }
        }

        // Falla con DbUpdateException (llave foránea) si el cliente ya tiene citas
        public bool Eliminar(int codCliente)
        {
            using (var db = ConexionBD.ObtenerContexto())
            {
                var actual = db.Clientes.Find(codCliente);
                if (actual == null) return false;

                db.Clientes.Remove(actual);
                return db.SaveChanges() > 0;
            }
        }
    }
}
