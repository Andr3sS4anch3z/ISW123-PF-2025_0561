using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Salon_Rosa.Datos;

namespace Salon_Rosa.Negocios
{
    public class ReportesBLL
    {
        public class ReporteBLL
        {
            // Pausa corta entre pasos para que se vean el progreso y el botón Cancelar
            // durante la demostración. Se puede poner en 0 para quitarla.
            public const int PausaDemostracionMs = 700;

            private static readonly CultureInfo CulturaRD = new CultureInfo("es-DO");

            private readonly CitaDAL _citaDAL = new CitaDAL();
            private readonly ServicioDAL _servicioDAL = new ServicioDAL();

            // ---------------------------------------------------------------
            // Genera el reporte sin congelar la ventana.
            // codEstilista = 0 significa "todos".
            // progreso recibe valores de 0 a 100.
            // Si se cancela, lanza OperationCanceledException (el formulario la atrapa).
            // ---------------------------------------------------------------
            public async Task<string> GenerarReporteAsync(
                DateTime desde, DateTime hasta, int codEstilista,
                IProgress<int> progreso, CancellationToken cancelacion)
            {
                if (hasta.Date < desde.Date)
                {
                    return "ERROR: La fecha final no puede ser anterior a la inicial.";
                }

                try
                {
                    progreso?.Report(5);

                    // Paso 1: comisiones (JOIN + GROUP BY)
                    List<ComisionEstilista> comisiones =
                        await Task.Run(() => _citaDAL.ObtenerComisiones(desde, hasta), cancelacion);

                    comisiones = comisiones
                        .Where(c => codEstilista == 0 || c.Cod_Estilista == codEstilista)
                        .ToList();

                    progreso?.Report(30);
                    await Pausa(cancelacion);

                    // Paso 2: citas y servicios para calcular los ingresos por servicio
                    List<Cita> citas = await Task.Run(() => _citaDAL.ObtenerTodos(), cancelacion);
                    List<Servicio> servicios = await Task.Run(() => _servicioDAL.ObtenerTodos(), cancelacion);

                    progreso?.Report(55);
                    await Pausa(cancelacion);

                    // Paso 3: ingresos por servicio con dos Dictionary
                    Dictionary<int, string> nombres = servicios.ToDictionary(s => s.Cod_Servicio, s => s.Nombre);
                    Dictionary<string, decimal> ingresos = new Dictionary<string, decimal>();

                    foreach (Cita cita in citas)
                    {
                        bool incluir =
                            cita.Estado == EstadoCita.Completada &&
                            cita.FechaHoraInicio.Date >= desde.Date &&
                            cita.FechaHoraInicio.Date <= hasta.Date &&
                            (codEstilista == 0 || cita.Cod_Estilista == codEstilista);

                        if (!incluir)
                        {
                            continue;
                        }

                        string nombre = nombres[cita.Cod_Servicio];

                        if (ingresos.ContainsKey(nombre))
                        {
                            ingresos[nombre] += cita.PrecioCobrado;
                        }
                        else
                        {
                            ingresos[nombre] = cita.PrecioCobrado;
                        }
                    }

                    progreso?.Report(80);
                    await Pausa(cancelacion);

                    // Paso 4: armar el texto
                    string texto = ConstruirTexto(desde, hasta, comisiones, ingresos);

                    progreso?.Report(100);
                    return texto;
                }
                catch (SqlException)
                {
                    return "ERROR: No se pudo acceder a la base de datos.";
                }
            }

            // Guarda el reporte en la carpeta Documentos con un nombre automático
            public async Task<string> ExportarAsync(string texto, CancellationToken cancelacion)
            {
                if (string.IsNullOrWhiteSpace(texto) || texto.StartsWith("ERROR"))
                {
                    return "ERROR: Primero debe generar un reporte válido.";
                }

                try
                {
                    string carpeta = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    string archivo = "ReporteComisiones_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
                    string ruta = Path.Combine(carpeta, archivo);

                    await File.WriteAllTextAsync(ruta, texto, Encoding.UTF8, cancelacion);
                    return "OK: Reporte guardado en " + ruta;
                }
                catch (IOException)
                {
                    return "ERROR: No se pudo guardar el archivo.";
                }
                catch (UnauthorizedAccessException)
                {
                    return "ERROR: No tiene permiso para guardar en la carpeta Documentos.";
                }
            }

            private static Task Pausa(CancellationToken cancelacion)
            {
                return PausaDemostracionMs > 0
                    ? Task.Delay(PausaDemostracionMs, cancelacion)
                    : Task.CompletedTask;
            }

            // ---------------------------------------------------------------
            // Armado del texto con StringBuilder y formato es-DO
            // ---------------------------------------------------------------
            private static string ConstruirTexto(
                DateTime desde, DateTime hasta,
                List<ComisionEstilista> comisiones,
                Dictionary<string, decimal> ingresos)
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("EL SALÓN DE ROSA - REPORTE DE COMISIONES");
                sb.AppendLine("Período: " + desde.ToString("dd/MM/yyyy", CulturaRD) +
                              " al " + hasta.ToString("dd/MM/yyyy", CulturaRD));
                sb.AppendLine("Generado: " + DateTime.Now.ToString("dd/MM/yyyy h:mm tt", CulturaRD));
                sb.AppendLine(new string('=', 52));
                sb.AppendLine();

                sb.AppendLine("COMISIONES POR ESTILISTA");
                if (comisiones.Count == 0)
                {
                    sb.AppendLine("No hay citas completadas en este período.");
                }
                else
                {
                    // Cada resultado del JOIN se convierte en una fila del reporte
                    List<FilaComision> filas = comisiones.Select(c => new FilaComision(c)).ToList();
                    sb.Append(ConstruirTabla(filas));

                    int totalCitas = comisiones.Sum(c => c.CitasCompletadas);
                    decimal totalComision = comisiones.Sum(c => c.TotalComision);
                    sb.AppendLine(new string('-', 52));
                    sb.AppendLine("TOTAL: " + totalCitas + " citas, comisión " + totalComision.ComoMoneda());
                }

                sb.AppendLine();
                sb.AppendLine("INGRESOS POR SERVICIO (citas completadas)");
                if (ingresos.Count == 0)
                {
                    sb.AppendLine("No hay citas completadas en este período.");
                }
                else
                {
                    foreach (KeyValuePair<string, decimal> par in ingresos.OrderBy(p => p.Key))
                    {
                        sb.AppendLine(Alinear(par.Key, 36, false) + Alinear(par.Value.ComoMoneda(), 16, true));
                    }

                    sb.AppendLine(new string('-', 52));
                    sb.AppendLine("TOTAL: " + ingresos.Values.Sum().ComoMoneda());
                }

                return sb.ToString();
            }

            // ---------------------------------------------------------------
            // Método genérico: arma una tabla de texto para cualquier tipo T.
            // Con reflection busca las propiedades marcadas con [ColumnaReporte],
            // las ordena y toma de ahí el título, el ancho y la alineación.
            // ---------------------------------------------------------------
            public static string ConstruirTabla<T>(IEnumerable<T> filas)
            {
                var columnas = typeof(T).GetProperties()
                    .Select(p => new { Propiedad = p, Atributo = p.GetCustomAttribute<ColumnaReporteAttribute>() })
                    .Where(x => x.Atributo != null)
                    .OrderBy(x => x.Atributo.Orden)
                    .ToList();

                StringBuilder sb = new StringBuilder();

                foreach (var col in columnas)
                {
                    sb.Append(Alinear(col.Atributo.Titulo, col.Atributo.Ancho, col.Atributo.AlinearDerecha));
                }
                sb.AppendLine();
                sb.AppendLine(new string('-', columnas.Sum(c => c.Atributo.Ancho)));

                foreach (T fila in filas)
                {
                    foreach (var col in columnas)
                    {
                        object valor = col.Propiedad.GetValue(fila);
                        sb.Append(Alinear(Formatear(valor), col.Atributo.Ancho, col.Atributo.AlinearDerecha));
                    }
                    sb.AppendLine();
                }

                return sb.ToString();
            }

            // Expresión switch con patrones según el tipo del valor
            private static string Formatear(object valor)
            {
                return valor switch
                {
                    null => string.Empty,
                    decimal d => d.ComoMoneda(),
                    DateTime f => f.ToString("dd/MM/yyyy h:mm tt", CulturaRD),
                    _ => valor.ToString() ?? string.Empty
                };
            }

            private static string Alinear(string texto, int ancho, bool derecha)
            {
                if (texto.Length > ancho - 1)
                {
                    texto = texto.Substring(0, ancho - 1);
                }

                return derecha ? texto.PadLeft(ancho) : texto.PadRight(ancho);
            }
        }
    }
}
