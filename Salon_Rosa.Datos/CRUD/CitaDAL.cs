using Microsoft.Data.SqlClient;
using Salon_Rosa.Datos.Conexion;
using Salon_Rosa.Datos.Modelos;
using System;
using System.Collections.Generic;

namespace Salon_Rosa.Datos.CRUD
{
    public class CitaDAL
    {
        private const string Columnas =
            "Cod_Cita, Cod_Cliente, Cod_Estilista, Cod_Servicio, FechaHoraInicio, FechaHoraFin, Estado, PrecioCobrado, Comision";

        public bool Insertar(Cita c)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                INSERT INTO CITA (Cod_Cliente, Cod_Estilista, Cod_Servicio, FechaHoraInicio, FechaHoraFin, Estado, PrecioCobrado)
                VALUES (@Cliente, @Estilista, @Servicio, @Inicio, @Fin, @Estado, @Precio)", con))
            {
                cmd.Parameters.AddWithValue("@Cliente", c.Cod_Cliente);
                cmd.Parameters.AddWithValue("@Estilista", c.Cod_Estilista);
                cmd.Parameters.AddWithValue("@Servicio", c.Cod_Servicio);
                cmd.Parameters.AddWithValue("@Inicio", c.FechaHoraInicio);
                cmd.Parameters.AddWithValue("@Fin", c.FechaHoraFin);
                cmd.Parameters.AddWithValue("@Estado", c.Estado.ToString());
                cmd.Parameters.AddWithValue("@Precio", c.PrecioCobrado);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
        }

        public List<Cita> ObtenerTodos()
        {
            var lista = new List<Cita>();

            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT " + Columnas + " FROM CITA ORDER BY FechaHoraInicio", con))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(LeerCita(reader));
                }
            }
            return lista;
        }

        public Cita ObtenerPorId(int codCita)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT " + Columnas + " FROM CITA WHERE Cod_Cita = @Cod", con))
            {
                cmd.Parameters.AddWithValue("@Cod", codCita);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return LeerCita(reader);
                    }
                    return null;
                }
            }
        }

        // Citas activas (no canceladas) de un estilista en un día.
        // La capa de negocios las usa para detectar choques de horario (regla 3).
        public List<Cita> ObtenerPorEstilistaYDia(int codEstilista, DateTime fecha)
        {
            var lista = new List<Cita>();
            DateTime dia = fecha.Date;

            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                SELECT " + Columnas + @"
                FROM CITA
                WHERE Cod_Estilista = @Estilista
                  AND Estado <> 'Cancelada'
                  AND FechaHoraInicio >= @Dia
                  AND FechaHoraInicio < @DiaSiguiente
                ORDER BY FechaHoraInicio", con))
            {
                cmd.Parameters.AddWithValue("@Estilista", codEstilista);
                cmd.Parameters.AddWithValue("@Dia", dia);
                cmd.Parameters.AddWithValue("@DiaSiguiente", dia.AddDays(1));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(LeerCita(reader));
                    }
                }
            }
            return lista;
        }

        // JOIN de CITA con CLIENTE, ESTILISTA y SERVICIO: llena la lista de frmCitas
        public List<DetalleCita> ObtenerDetalle()
        {
            var lista = new List<DetalleCita>();

            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                SELECT  c.Cod_Cita,
                        cl.Nombre + ' ' + cl.Apellido,
                        e.Nombre  + ' ' + e.Apellido,
                        s.Nombre,
                        c.FechaHoraInicio, c.FechaHoraFin, c.Estado, c.PrecioCobrado, c.Comision
                FROM CITA c
                JOIN CLIENTE   cl ON cl.Cod_Cliente  = c.Cod_Cliente
                JOIN ESTILISTA e  ON e.Cod_Estilista = c.Cod_Estilista
                JOIN SERVICIO  s  ON s.Cod_Servicio  = c.Cod_Servicio
                ORDER BY c.FechaHoraInicio", con))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(new DetalleCita(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetDateTime(4),
                        reader.GetDateTime(5),
                        Enum.Parse<EstadoCita>(reader.GetString(6)),
                        reader.GetDecimal(7),
                        reader.IsDBNull(8) ? (decimal?)null : reader.GetDecimal(8)));
                }
            }
            return lista;
        }

        // JOIN + GROUP BY: comisiones de las citas completadas entre dos fechas (inclusive)
        public List<ComisionEstilista> ObtenerComisiones(DateTime desde, DateTime hasta)
        {
            var lista = new List<ComisionEstilista>();

            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                SELECT  e.Cod_Estilista,
                        e.Nombre + ' ' + e.Apellido AS Estilista,
                        COUNT(*)                    AS CitasCompletadas,
                        SUM(c.Comision)             AS TotalComision
                FROM CITA c
                JOIN ESTILISTA e ON e.Cod_Estilista = c.Cod_Estilista
                WHERE c.Estado = 'Completada'
                  AND c.FechaHoraInicio >= @Desde
                  AND c.FechaHoraInicio < @Hasta
                GROUP BY e.Cod_Estilista, e.Nombre, e.Apellido
                ORDER BY Estilista", con))
            {
                cmd.Parameters.AddWithValue("@Desde", desde.Date);
                cmd.Parameters.AddWithValue("@Hasta", hasta.Date.AddDays(1));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new ComisionEstilista(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetInt32(2),
                            reader.GetDecimal(3)));
                    }
                }
            }
            return lista;
        }

        // Para Confirmada y Cancelada. Para Completada se usa Completar,
        // porque la tabla exige que una cita completada tenga comisión.
        public bool CambiarEstado(int codCita, EstadoCita nuevoEstado)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "UPDATE CITA SET Estado = @Estado WHERE Cod_Cita = @Cod", con))
            {
                cmd.Parameters.AddWithValue("@Cod", codCita);
                cmd.Parameters.AddWithValue("@Estado", nuevoEstado.ToString());

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
        }

        // Pasa la cita a Completada y guarda su comisión en la misma operación (regla 5)
        public bool Completar(int codCita, decimal comision)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                UPDATE CITA SET
                    Estado   = 'Completada',
                    Comision = @Comision
                WHERE Cod_Cita = @Cod", con))
            {
                cmd.Parameters.AddWithValue("@Cod", codCita);
                cmd.Parameters.AddWithValue("@Comision", comision);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;
            }
        }

        private Cita LeerCita(SqlDataReader reader)
        {
            return new Cita
            {
                Cod_Cita = reader.GetInt32(0),
                Cod_Cliente = reader.GetInt32(1),
                Cod_Estilista = reader.GetInt32(2),
                Cod_Servicio = reader.GetInt32(3),
                FechaHoraInicio = reader.GetDateTime(4),
                FechaHoraFin = reader.GetDateTime(5),
                Estado = Enum.Parse<EstadoCita>(reader.GetString(6)),
                PrecioCobrado = reader.GetDecimal(7),
                Comision = reader.IsDBNull(8) ? (decimal?)null : reader.GetDecimal(8)
            };
        }
    }
}
