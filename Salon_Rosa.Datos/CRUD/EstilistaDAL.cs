using Microsoft.Data.SqlClient;
using Salon_Rosa.Datos.Conexion;
using Salon_Rosa.Datos.Modelos;
using System;
using System .Collections.Generic;

namespace Salon_Rosa.Datos.CRUD
{
    // No tiene Eliminar: a un estilista no se le borra, se desactiva con Actualizar
    // (Activo = false), para conservar el historial de sus citas.
    public class EstilistaDAL
    {
        public bool Insertar(Estilista e)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                INSERT INTO ESTILISTA (Nombre, Apellido, Telefono, Activo)
                VALUES (@Nombre, @Apellido, @Telefono, @Activo)", con))
            {
                cmd.Parameters.AddWithValue("@Nombre", e.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", e.Apellido);
                cmd.Parameters.AddWithValue("@Telefono", e.Telefono);
                cmd.Parameters.AddWithValue("@Activo", e.Activo);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
        }

        public List<Estilista> ObtenerTodos()
        {
            var lista = new List<Estilista>();

            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT Cod_Estilista, Nombre, Apellido, Telefono, Activo FROM ESTILISTA ORDER BY Nombre, Apellido", con))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(LeerEstilista(reader));
                }
            }
            return lista;
        }

        public Estilista ObtenerPorId(int codEstilista)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT Cod_Estilista, Nombre, Apellido, Telefono, Activo FROM ESTILISTA WHERE Cod_Estilista = @Cod", con))
            {
                cmd.Parameters.AddWithValue("@Cod", codEstilista);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return LeerEstilista(reader);
                    }
                    return null;
                }
            }
        }

        public List<Estilista> Buscar(string texto)
        {
            var lista = new List<Estilista>();

            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                SELECT Cod_Estilista, Nombre, Apellido, Telefono, Activo
                FROM ESTILISTA
                WHERE Nombre LIKE @Texto OR Apellido LIKE @Texto OR Telefono LIKE @Texto
                ORDER BY Nombre, Apellido", con))
            {
                cmd.Parameters.AddWithValue("@Texto", "%" + texto + "%");
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(LeerEstilista(reader));
                    }
                }
            }
            return lista;
        }

        // Al insertar se pasa codExcluir = 0; al actualizar, el código del estilista editado
        public bool ExisteTelefono(string telefono, int codExcluir)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM ESTILISTA WHERE Telefono = @Telefono AND Cod_Estilista <> @Cod", con))
            {
                cmd.Parameters.AddWithValue("@Telefono", telefono);
                cmd.Parameters.AddWithValue("@Cod", codExcluir);

                int cantidad = (int)cmd.ExecuteScalar();
                return cantidad > 0;
            }
        }

        public bool Actualizar(Estilista e)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                UPDATE ESTILISTA SET
                    Nombre   = @Nombre,
                    Apellido = @Apellido,
                    Telefono = @Telefono,
                    Activo   = @Activo
                WHERE Cod_Estilista = @Cod", con))
            {
                cmd.Parameters.AddWithValue("@Cod", e.Cod_Estilista);
                cmd.Parameters.AddWithValue("@Nombre", e.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", e.Apellido);
                cmd.Parameters.AddWithValue("@Telefono", e.Telefono);
                cmd.Parameters.AddWithValue("@Activo", e.Activo);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
        }

        private Estilista LeerEstilista(SqlDataReader reader)
        {
            return new Estilista
            {
                Cod_Estilista = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Apellido = reader.GetString(2),
                Telefono = reader.GetString(3),
                Activo = reader.GetBoolean(4)
            };
        }
    }    
}