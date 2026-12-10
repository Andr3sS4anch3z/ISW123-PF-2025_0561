using Microsoft.Data.SqlClient;
using Salon_Rosa.Datos;
using Salon_Rosa.Datos.CRUD;
using Salon_Rosa.Datos.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Salon_Rosa.Negocios.BLL
{
    public class ServicioBLL
    { 
        // Regla 2: un servicio dura entre 30 minutos y 3 horas

        public const int DuracionMinima = 30;
        public const int DuracionMaxima = 180;

        private readonly ServicioDAL _dal = new ServicioDAL();

        public string Registrar(Servicio s)
        {
            string error = ValidarYLimpiar(s);
            if (error != null)
            {
                return error;
            }

            try
            {
                if (_dal.ExisteNombre(s.Nombre, 0))
                {
                    return "ERROR: Ya existe un servicio con ese nombre.";
                }

                bool ok = _dal.Insertar(s);
                return ok
                    ? "OK: Servicio registrado exitosamente."
                    : "ERROR: No se pudo guardar en la base de datos.";
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return "ERROR: Ya existe un servicio con ese nombre.";
            }
            catch (SqlException)
            {
                return "ERROR: No se pudo acceder a la base de datos.";
            }
        }

        public string Actualizar(Servicio s)
        {
            if (s.Cod_Servicio <= 0)
            {
                return "ERROR: Debe seleccionar un servicio.";
            }

            string error = ValidarYLimpiar(s);
            if (error != null)
            {
                return error;
            }

            try
            {
                if (_dal.ExisteNombre(s.Nombre, s.Cod_Servicio))
                {
                    return "ERROR: Ya existe otro servicio con ese nombre.";
                }

                bool ok = _dal.Actualizar(s);
                return ok
                    ? "OK: Servicio actualizado exitosamente."
                    : "ERROR: El servicio no existe.";
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return "ERROR: Ya existe otro servicio con ese nombre.";
            }
            catch (SqlException)
            {
                return "ERROR: No se pudo acceder a la base de datos.";
            }
        }

        public string Eliminar(int codServicio)
        {
            if (codServicio <= 0)
            {
                return "ERROR: Debe seleccionar un servicio.";
            }

            try
            {
                bool ok = _dal.Eliminar(codServicio);
                return ok
                    ? "OK: Servicio eliminado."
                    : "ERROR: El servicio no existe.";
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return "ERROR: No se puede eliminar un servicio que ya se usó en citas.";
            }
            catch (SqlException)
            {
                return "ERROR: No se pudo acceder a la base de datos.";
            }
        }

        public List<Servicio> ObtenerTodos()
        {
            return _dal.ObtenerTodos();
        }

        public Servicio ObtenerPorId(int codServicio)
        {
            return _dal.ObtenerPorId(codServicio);
        }

        // Búsqueda sin importar mayúsculas ni minúsculas
        public List<Servicio> Buscar(string texto)
        {
            List<Servicio> todos = _dal.ObtenerTodos();

            if (string.IsNullOrWhiteSpace(texto))
            {
                return todos;
            }

            texto = texto.Trim();

            return todos.Where(s => s.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase))
                        .ToList();
        }

        private string ValidarYLimpiar(Servicio s)
        {
            if (string.IsNullOrWhiteSpace(s.Nombre))
            {
                return "ERROR: El nombre del servicio es obligatorio.";
            }

            if (s.Nombre.Trim().Length > 80)
            {
                return "ERROR: El nombre no puede pasar de 80 caracteres.";
            }

            if (s.Precio <= 0)
            {
                return "ERROR: El precio debe ser mayor que 0.";
            }

            if (s.Precio != Math.Round(s.Precio, 2))
            {
                return "ERROR: El precio solo puede tener 2 decimales.";
            }

            if (s.Precio > 99999999.99m)
            {
                return "ERROR: El precio es demasiado alto.";
            }

            if (s.DuracionMinutos < DuracionMinima || s.DuracionMinutos > DuracionMaxima)
            {
                return "ERROR: La duración debe estar entre 30 minutos y 3 horas (180 minutos).";
            }

            s.Nombre = s.Nombre.Trim();
            return null;
        }
    }
}
