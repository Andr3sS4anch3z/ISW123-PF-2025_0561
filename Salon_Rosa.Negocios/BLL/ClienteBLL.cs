using Microsoft.Data.SqlClient;
using Salon_Rosa.Datos;
using Salon_Rosa.Datos.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using static Salon_Rosa.Datos.CRUD.ClinteDAL;

namespace Salon_Rosa.Negocios.BLL
{
    public class ClienteBLL
    {
        private readonly ClienteDAL _dal = new ClienteDAL();

        public string Registrar(Cliente c)
        {
            string error = ValidarYLimpiar(c);
            if (error != null)
            {
                return error;
            }

            try
            {
                if (_dal.ExisteTelefono(c.Telefono, 0))
                {
                    return "ERROR: Ya existe un cliente con ese teléfono.";
                }

                bool ok = _dal.Insertar(c);
                return ok
                    ? "OK: Cliente registrado exitosamente."
                    : "ERROR: No se pudo guardar en la base de datos.";
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return "ERROR: Ya existe un cliente con ese teléfono.";
            }
            catch (SqlException)
            {
                return "ERROR: No se pudo acceder a la base de datos.";
            }
        }

        public string Actualizar(Cliente c)
        {
            if (c.Cod_Cliente <= 0)
            {
                return "ERROR: Debe seleccionar un cliente.";
            }

            string error = ValidarYLimpiar(c);
            if (error != null)
            {
                return error;
            }

            try
            {
                if (_dal.ExisteTelefono(c.Telefono, c.Cod_Cliente))
                {
                    return "ERROR: Ya existe otro cliente con ese teléfono.";
                }

                bool ok = _dal.Actualizar(c);
                return ok
                    ? "OK: Cliente actualizado exitosamente."
                    : "ERROR: El cliente no existe.";
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return "ERROR: Ya existe otro cliente con ese teléfono.";
            }
            catch (SqlException)
            {
                return "ERROR: No se pudo acceder a la base de datos.";
            }
        }

        public string Eliminar(int codCliente)
        {
            if (codCliente <= 0)
            {
                return "ERROR: Debe seleccionar un cliente.";
            }

            try
            {
                bool ok = _dal.Eliminar(codCliente);
                return ok
                    ? "OK: Cliente eliminado."
                    : "ERROR: El cliente no existe.";
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return "ERROR: No se puede eliminar un cliente que tiene citas registradas.";
            }
            catch (SqlException)
            {
                return "ERROR: No se pudo acceder a la base de datos.";
            }
        }

        public List<Cliente> ObtenerTodos()
        {
            return _dal.ObtenerTodos();
        }

        public Cliente ObtenerPorId(int codCliente)
        {
            return _dal.ObtenerPorId(codCliente);
        }

        // Búsqueda sin importar mayúsculas ni minúsculas
        public List<Cliente> Buscar(string texto)
        {
            List<Cliente> todos = _dal.ObtenerTodos();

            if (string.IsNullOrWhiteSpace(texto))
            {
                return todos;
            }

            texto = texto.Trim();

            return todos.Where(c =>
                    c.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    c.Apellido.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    c.Telefono.Contains(texto))
                .ToList();
        }

        // Devuelve el mensaje de error, o null si todo está bien.
        // También limpia los espacios y le da formato al teléfono.
        private string ValidarYLimpiar(Cliente c)
        {
            if (string.IsNullOrWhiteSpace(c.Nombre) ||
                string.IsNullOrWhiteSpace(c.Apellido) ||
                string.IsNullOrWhiteSpace(c.Telefono))
            {
                return "ERROR: Todos los campos son obligatorios.";
            }

            if (c.Nombre.Trim().Length > 50 || c.Apellido.Trim().Length > 50)
            {
                return "ERROR: El nombre y el apellido no pueden pasar de 50 caracteres.";
            }

            if (!Validaciones.TelefonoValido(c.Telefono, out string telefono))
            {
                return "ERROR: El teléfono debe tener 10 dígitos (ejemplo: 809-555-0101).";
            }

            c.Nombre = c.Nombre.Trim();
            c.Apellido = c.Apellido.Trim();
            c.Telefono = telefono;
            return null;
        }
    }
}
