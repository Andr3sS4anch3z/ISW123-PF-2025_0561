using Microsoft.Data.SqlClient;
using Salon_Rosa.Datos;
using Salon_Rosa.Datos.CRUD;
using Salon_Rosa.Datos.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Salon_Rosa.Negocios.BLL
{
    // No tiene Eliminar: a un estilista no se le borra, se desactiva con Actualizar
    // (Activo = false), para no perder el historial de sus citas.
    public class EstilistasBLL
    {
        private readonly EstilistaDAL _dal = new EstilistaDAL();

        public string Registrar(Estilista e)
        {
            string error = ValidarYLimpiar(e);
            if (error != null)
            {
                return error;
            }

            try
            {
                if (_dal.ExisteTelefono(e.Telefono, 0))
                {
                    return "ERROR: Ya existe un estilista con ese teléfono.";
                }

                bool ok = _dal.Insertar(e);
                return ok
                    ? "OK: Estilista registrado exitosamente."
                    : "ERROR: No se pudo guardar en la base de datos.";
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return "ERROR: Ya existe un estilista con ese teléfono.";
            }
            catch (SqlException)
            {
                return "ERROR: No se pudo acceder a la base de datos.";
            }
        }

        public string Actualizar(Estilista e)
        {
            if (e.Cod_Estilista <= 0)
            {
                return "ERROR: Debe seleccionar un estilista.";
            }

            string error = ValidarYLimpiar(e);
            if (error != null)
            {
                return error;
            }

            try
            {
                if (_dal.ExisteTelefono(e.Telefono, e.Cod_Estilista))
                {
                    return "ERROR: Ya existe otro estilista con ese teléfono.";
                }

                bool ok = _dal.Actualizar(e);
                return ok
                    ? "OK: Estilista actualizado exitosamente."
                    : "ERROR: El estilista no existe.";
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return "ERROR: Ya existe otro estilista con ese teléfono.";
            }
            catch (SqlException)
            {
                return "ERROR: No se pudo acceder a la base de datos.";
            }
        }

        // incluirInactivos = false devuelve solo los estilistas activos
        public List<Estilista> ObtenerTodos(bool incluirInactivos)
        {
            List<Estilista> todos = _dal.ObtenerTodos();

            return incluirInactivos
                ? todos
                : todos.Where(e => e.Activo).ToList();
        }

        public Estilista ObtenerPorId(int codEstilista)
        {
            return _dal.ObtenerPorId(codEstilista);
        }

        // Búsqueda sin importar mayúsculas ni minúsculas
        public List<Estilista> Buscar(string texto, bool incluirInactivos)
        {
            List<Estilista> lista = ObtenerTodos(incluirInactivos);

            if (string.IsNullOrWhiteSpace(texto))
            {
                return lista;
            }

            texto = texto.Trim();

            return lista.Where(e =>
                    e.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    e.Apellido.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    e.Telefono.Contains(texto))
                .ToList();
        }

        private string ValidarYLimpiar(Estilista e)
        {
            if (string.IsNullOrWhiteSpace(e.Nombre) ||
                string.IsNullOrWhiteSpace(e.Apellido) ||
                string.IsNullOrWhiteSpace(e.Telefono))
            {
                return "ERROR: Todos los campos son obligatorios.";
            }

            if (e.Nombre.Trim().Length > 50 || e.Apellido.Trim().Length > 50)
            {
                return "ERROR: El nombre y el apellido no pueden pasar de 50 caracteres.";
            }

            if (!Validaciones.TelefonoValido(e.Telefono, out string telefono))
            {
                return "ERROR: El teléfono debe tener 10 dígitos (ejemplo: 809-555-0201).";
            }

            e.Nombre = e.Nombre.Trim();
            e.Apellido = e.Apellido.Trim();
            e.Telefono = telefono;
            return null;
        }
    }
}
