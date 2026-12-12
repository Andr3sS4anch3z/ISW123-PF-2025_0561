using Salon_Rosa.Datos;
using Salon_Rosa.Negocios;
using static Salon_Rosa.Negocios.ReportesBLL;

namespace ISW123_PF_2025_0561
{
    public partial class frmReportes : Form
    {
        private readonly ReporteBLL _bll = new ReporteBLL();
        private readonly EstilistasBLL _estilistaBLL = new EstilistasBLL();

        // Permite cancelar el reporte mientras se genera
        private CancellationTokenSource? _cts;

        public frmReportes()
        {
            InitializeComponent();
        }

        private void frmReportes_Load(object? sender, EventArgs e)
        {
            ConfigurarControles();
            CargarEstilistas();
            EstablecerProcesando(false);
        }

        // Propiedades que normalmente se ponen en el diseñador
        private void ConfigurarControles()
        {
            this.Text = "Reporte de comisiones";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;

            cboEstilista.DropDownStyle = ComboBoxStyle.DropDownList;

            // Fuente de ancho fijo para que las columnas del reporte queden alineadas
            txtReporte.Multiline = true;
            txtReporte.ReadOnly = true;
            txtReporte.ScrollBars = ScrollBars.Both;
            txtReporte.WordWrap = false;
            txtReporte.Font = new Font("Consolas", 10F);

            pgbProgreso.Minimum = 0;      // borrar si no usan ProgressBar
            pgbProgreso.Maximum = 100;    // borrar si no usan ProgressBar
            pgbProgreso.Value = 0;        // borrar si no usan ProgressBar

            lblEstado.Text = "Listo para generar";
        }

        // "Todos" más todos los estilistas, incluidos los inactivos (también cobraron comisiones)
        private void CargarEstilistas()
        {
            List<Estilista> lista = _estilistaBLL.ObtenerTodos(true);
            lista.Insert(0, new Estilista { Cod_Estilista = 0, Nombre = "Todos", Apellido = string.Empty });

            cboEstilista.DisplayMember = "NombreCompleto";
            cboEstilista.ValueMember = "Cod_Estilista";
            cboEstilista.DataSource = lista;
        }

        // Mientras se genera el reporte: solo el botón Cancelar está activo
        private void EstablecerProcesando(bool procesando)
        {
            btnGenerar.Enabled = !procesando;
            btnExportar.Enabled = !procesando;
            btnCancelarProceso.Enabled = procesando;
            dtpDesde.Enabled = !procesando;
            dtpHasta.Enabled = !procesando;
            cboEstilista.Enabled = !procesando;
        }

        // Muestra el mensaje de la capa de negocios sin el prefijo "OK:" o "ERROR:"
        private void MostrarResultado(string resultado)
        {
            bool ok = resultado.StartsWith("OK");
            string mensaje = resultado.Substring(resultado.IndexOf(':') + 1).Trim();

            MessageBox.Show(
                mensaje,
                ok ? "Listo" : "Atención",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        // async void es lo normal en eventos de botones. La ventana no se congela porque
        // el trabajo corre en otro hilo y aquí solo se espera con await.
        private async void btnGenerar_Click(object? sender, EventArgs e)
        {
            _cts = new CancellationTokenSource();
            EstablecerProcesando(true);
            txtReporte.Clear();
            pgbProgreso.Value = 0;   // borrar si no usan ProgressBar

            int codEstilista = cboEstilista.SelectedValue is int cod ? cod : 0;

            // Progress<int> ejecuta su código en el hilo de la ventana,
            // así que puede tocar los controles sin problema
            var progreso = new Progress<int>(valor =>
            {
                pgbProgreso.Value = valor;   // borrar si no usan ProgressBar
                lblEstado.Text = "Procesando... " + valor + " %";
            });

            try
            {
                string reporte = await _bll.GenerarReporteAsync(
                    dtpDesde.Value, dtpHasta.Value, codEstilista, progreso, _cts.Token);

                if (reporte.StartsWith("ERROR"))
                {
                    lblEstado.Text = "Error";
                    MostrarResultado(reporte);
                }
                else
                {
                    txtReporte.Text = reporte;
                    lblEstado.Text = "Listo";
                }
            }
            catch (OperationCanceledException)
            {
                if (IsDisposed)
                {
                    return;
                }

                lblEstado.Text = "Cancelado";
                pgbProgreso.Value = 0;   // borrar si no usan ProgressBar
            }
            finally
            {
                _cts?.Dispose();
                _cts = null;

                if (!IsDisposed)
                {
                    EstablecerProcesando(false);
                }
            }
        }

        private void btnCancelarProceso_Click(object? sender, EventArgs e)
        {
            lblEstado.Text = "Cancelando...";
            _cts?.Cancel();
        }

        private async void btnExportar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReporte.Text))
            {
                MessageBox.Show("Primero genere un reporte.", "Atención",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnExportar.Enabled = false;

            try
            {
                string resultado = await _bll.ExportarAsync(txtReporte.Text, CancellationToken.None);
                MostrarResultado(resultado);
            }
            finally
            {
                btnExportar.Enabled = true;
            }
        }

        // Si se cierra la ventana a mitad de un reporte, se cancela el proceso
        private void frmReportes_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _cts?.Cancel();
        }
    }
}
