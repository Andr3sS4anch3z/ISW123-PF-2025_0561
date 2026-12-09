using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Salon_Rosa.Datos.Conexion;
using Salon_Rosa.Datos.Modelos;

namespace Salon_Rosa.Datos.CRUD
{
    public class ServicioDAL
    {
        public bool Insertar(Servicio s)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                INSERT INTO SERVICIO (Nombre, Precio, DuracionMinutos)
                VALUES (@Nombre, @Precio, @Duracion)", con))
            {
                cmd.Parameters.AddWithValue("@Nombre", s.Nombre);
                cmd.Parameters.AddWithValue("@Precio", s.Precio);
                cmd.Parameters.AddWithValue("@Duracion", s.DuracionMinutos);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
        }

        public List<Servicio> ObtenerTodos()
        {
            var lista = new List<Servicio>();

            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT Cod_Servicio, Nombre, Precio, DuracionMinutos FROM SERVICIO ORDER BY Nombre", con))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(LeerServicio(reader));
                }
            }
            return lista;
        }

        public Servicio ObtenerPorId(int codServicio)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT Cod_Servicio, Nombre, Precio, DuracionMinutos FROM SERVICIO WHERE Cod_Servicio = @Cod", con))
            {
                cmd.Parameters.AddWithValue("@Cod", codServicio);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return LeerServicio(reader);
                    }
                    return null;
                }
            }
        }

        public List<Servicio> Buscar(string texto)
        {
            var lista = new List<Servicio>();

            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                SELECT Cod_Servicio, Nombre, Precio, DuracionMinutos
                FROM SERVICIO
                WHERE Nombre LIKE @Texto
                ORDER BY Nombre", con))
            {
                cmd.Parameters.AddWithValue("@Texto", "%" + texto + "%");
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(LeerServicio(reader));
                    }
                }
            }
            return lista;
        }

        // Al insertar se pasa codExcluir = 0; al actualizar, el código del servicio editado
        public bool ExisteNombre(string nombre, int codExcluir)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM SERVICIO WHERE Nombre = @Nombre AND Cod_Servicio <> @Cod", con))
            {
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Cod", codExcluir);

                int cantidad = (int)cmd.ExecuteScalar();
                return cantidad > 0;
            }
        }

        public bool Actualizar(Servicio s)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                UPDATE SERVICIO SET
                    Nombre          = @Nombre,
                    Precio          = @Precio,
                    DuracionMinutos = @Duracion
                WHERE Cod_Servicio = @Cod", con))
            {
                cmd.Parameters.AddWithValue("@Cod", s.Cod_Servicio);
                cmd.Parameters.AddWithValue("@Nombre", s.Nombre);
                cmd.Parameters.AddWithValue("@Precio", s.Precio);
                cmd.Parameters.AddWithValue("@Duracion", s.DuracionMinutos);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
        }

        // Falla con SqlException (error 547) si el servicio ya se usó en alguna cita
        public bool Eliminar(int codServicio)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "DELETE FROM SERVICIO WHERE Cod_Servicio = @Cod", con))
            {
                cmd.Parameters.AddWithValue("@Cod", codServicio);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
        }

        private Servicio LeerServicio(SqlDataReader reader)
        {
            return new Servicio
            {
                Cod_Servicio = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Precio = reader.GetDecimal(2),
                DuracionMinutos = reader.GetInt32(3)
            };
        }
    }
}
