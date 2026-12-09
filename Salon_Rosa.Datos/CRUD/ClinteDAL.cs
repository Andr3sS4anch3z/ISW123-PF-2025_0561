using Microsoft.Data.SqlClient;
using Salon_Rosa.Datos.Conexion;
using Salon_Rosa.Datos.Modelos;
using System;
using System.Collections.Generic;

namespace Salon_Rosa.Datos.CRUD
{
    public class ClinteDAL
    {
        public class ClienteDAL
        {
            public bool Insertar(Cliente c)
            {
                using (var con = ConexionBD.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                INSERT INTO CLIENTE (Nombre, Apellido, Telefono)
                VALUES (@Nombre, @Apellido, @Telefono)", con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", c.Apellido);
                    cmd.Parameters.AddWithValue("@Telefono", c.Telefono);

                    int filas = cmd.ExecuteNonQuery();
                    return filas > 0;
                }
            }

            public List<Cliente> ObtenerTodos()
            {
                var lista = new List<Cliente>();

                using (var con = ConexionBD.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Cod_Cliente, Nombre, Apellido, Telefono, FechaRegistro FROM CLIENTE ORDER BY Nombre, Apellido", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(LeerCliente(reader));
                    }
                }
                return lista;
            }

            public Cliente ObtenerPorId(int codCliente)
            {
                using (var con = ConexionBD.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Cod_Cliente, Nombre, Apellido, Telefono, FechaRegistro FROM CLIENTE WHERE Cod_Cliente = @Cod", con))
                {
                    cmd.Parameters.AddWithValue("@Cod", codCliente);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return LeerCliente(reader);
                        }
                        return null;
                    }
                }
            }

            // Busca por nombre, apellido o teléfono.
            // Con la configuración normal de SQL Server, LIKE ignora mayúsculas.
            public List<Cliente> Buscar(string texto)
            {
                var lista = new List<Cliente>();

                using (var con = ConexionBD.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                SELECT Cod_Cliente, Nombre, Apellido, Telefono, FechaRegistro
                FROM CLIENTE
                WHERE Nombre LIKE @Texto OR Apellido LIKE @Texto OR Telefono LIKE @Texto
                ORDER BY Nombre, Apellido", con))
                {
                    cmd.Parameters.AddWithValue("@Texto", "%" + texto + "%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(LeerCliente(reader));
                        }
                    }
                }
                return lista;
            }

            // Para avisar de un teléfono repetido antes de guardar.
            // Al insertar se pasa codExcluir = 0; al actualizar, el código del cliente editado.
            public bool ExisteTelefono(string telefono, int codExcluir)
            {
                using (var con = ConexionBD.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM CLIENTE WHERE Telefono = @Telefono AND Cod_Cliente <> @Cod", con))
                {
                    cmd.Parameters.AddWithValue("@Telefono", telefono);
                    cmd.Parameters.AddWithValue("@Cod", codExcluir);

                    int cantidad = (int)cmd.ExecuteScalar();
                    return cantidad > 0;
                }
            }

            public bool Actualizar(Cliente c)
            {
                using (var con = ConexionBD.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                UPDATE CLIENTE SET
                    Nombre   = @Nombre,
                    Apellido = @Apellido,
                    Telefono = @Telefono
                WHERE Cod_Cliente = @Cod", con))
                {
                    cmd.Parameters.AddWithValue("@Cod", c.Cod_Cliente);
                    cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", c.Apellido);
                    cmd.Parameters.AddWithValue("@Telefono", c.Telefono);

                    int filas = cmd.ExecuteNonQuery();
                    return filas > 0;
                }
            }

            // Falla con SqlException (error 547) si el cliente ya tiene citas
            public bool Eliminar(int codCliente)
            {
                using (var con = ConexionBD.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "DELETE FROM CLIENTE WHERE Cod_Cliente = @Cod", con))
                {
                    cmd.Parameters.AddWithValue("@Cod", codCliente);

                    int filas = cmd.ExecuteNonQuery();
                    return filas > 0;
                }
            }

            // Convierte la fila actual del reader en un objeto Cliente
            private Cliente LeerCliente(SqlDataReader reader)
            {
                return new Cliente
                {
                    Cod_Cliente = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Apellido = reader.GetString(2),
                    Telefono = reader.GetString(3),
                    FechaRegistro = reader.GetDateTime(4)
                };
            }
        }
    }
}
