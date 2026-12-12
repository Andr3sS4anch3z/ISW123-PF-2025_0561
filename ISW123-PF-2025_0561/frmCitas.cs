using System.Globalization;
using Salon_Rosa.Datos;
using Salon_Rosa.Negocios;

namespace ISW123_PF_2025_0561
{
    public partial class frmCitas : Form
    {
        private readonly CitaBLL _citaBLL = new CitaBLL();
        private readonly ClienteBLL _clienteBLL = new ClienteBLL();
        private readonly EstilistasBLL _estilistaBLL = new EstilistasBLL();
        private readonly ServicioBLL _servicioBLL = new ServicioBLL();

        private static readonly CultureInfo CulturaRD = new CultureInfo("es-DO");

        // Evita que los eventos de los controles se ejecuten mientras se están llenando
        private bool _cargando = false;

        public frmCitas()
        {
            InitializeComponent();
        }

        private void frmCitas_Load(object? sender, EventArgs e)
        {
            _cargando = true;
            ConfigurarControles();
            CargarCombos();
            _cargando = false;

            CargarCitas();
            LimpiarAgendar();
        }

        // Propiedades que normalmente se ponen en el diseñador
        private void ConfigurarControles()
        {
            this.Text = "Citas";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Los ComboBox solo permiten elegir, no escribir
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstilista.DropDownStyle = ComboBoxStyle.DropDownList;
            cboServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;

            // Fecha: no se puede elegir un día que ya pasó
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.MinDate = DateTime.Today;

            // Hora: se edita con flechas y se muestra con AM/PM
            dtpHora.Format = DateTimePickerFormat.Custom;
            dtpHora.CustomFormat = "hh:mm tt";
            dtpHora.ShowUpDown = true;

            dtpFiltroFecha.Format = DateTimePickerFormat.Short;
            dtpFiltroFecha.Enabled = false;

            // Filtro de estado: "Todos" y los 4 estados del enum
            cboFiltroEstado.Items.Clear();
            cboFiltroEstado.Items.Add("Todos");
            foreach (EstadoCita estado in Enum.GetValues<EstadoCita>())
            {
                cboFiltroEstado.Items.Add(estado);
            }
            cboFiltroEstado.SelectedIndex = 0;

            dgvCitas.ReadOnly = true;
            dgvCitas.AllowUserToAddRows = false;
            dgvCitas.AllowUserToDeleteRows = false;
            dgvCitas.MultiSelect = false;
            dgvCitas.RowHeadersVisible = false;
            dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ConfigurarColumnas();
        }

        // Las columnas se definen una sola vez; cada una toma sus datos de una propiedad de DetalleCita
        private void ConfigurarColumnas()
        {
            dgvCitas.AutoGenerateColumns = false;
            dgvCitas.Columns.Clear();

            dgvCitas.Columns.Add(CrearColumna("Cod_Cita", "Cod_Cita", "Código", 8));
            dgvCitas.Columns.Add(CrearColumna("Cliente", "Cliente", "Cliente", 17));
            dgvCitas.Columns.Add(CrearColumna("Estilista", "Estilista", "Estilista", 17));
            dgvCitas.Columns.Add(CrearColumna("Servicio", "Servicio", "Servicio", 17));

            // La fecha y las dos horas salen de FechaHoraInicio y FechaHoraFin, con distinto formato
            DataGridViewTextBoxColumn fecha = CrearColumna("Fecha", "FechaHoraInicio", "Fecha", 11);
            fecha.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvCitas.Columns.Add(fecha);

            DataGridViewTextBoxColumn inicio = CrearColumna("Inicio", "FechaHoraInicio", "Inicio", 10);
            inicio.DefaultCellStyle.Format = "h:mm tt";
            inicio.DefaultCellStyle.FormatProvider = CulturaRD;
            dgvCitas.Columns.Add(inicio);

            DataGridViewTextBoxColumn fin = CrearColumna("Fin", "FechaHoraFin", "Fin", 10);
            fin.DefaultCellStyle.Format = "h:mm tt";
            fin.DefaultCellStyle.FormatProvider = CulturaRD;
            dgvCitas.Columns.Add(fin);

            dgvCitas.Columns.Add(CrearColumna("Estado", "Estado", "Estado", 11));

            DataGridViewTextBoxColumn precio = CrearColumna("Precio", "PrecioCobrado", "Precio", 12);
            precio.DefaultCellStyle.Format = "C2";
            precio.DefaultCellStyle.FormatProvider = CulturaRD;
            precio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvCitas.Columns.Add(precio);

            // La comisión es nula hasta que la cita se completa
            DataGridViewTextBoxColumn comision = CrearColumna("Comision", "Comision", "Comisión", 12);
            comision.DefaultCellStyle.Format = "C2";
            comision.DefaultCellStyle.FormatProvider = CulturaRD;
            comision.DefaultCellStyle.NullValue = "—";
            comision.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvCitas.Columns.Add(comision);
        }

        private DataGridViewTextBoxColumn CrearColumna(string nombre, string propiedad, string titulo, float peso)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = nombre,
                DataPropertyName = propiedad,   // propiedad de DetalleCita de donde salen los datos
                HeaderText = titulo,
                FillWeight = peso
            };
        }

        // Llena los tres ComboBox de la zona de agendar
        private void CargarCombos()
        {
            cboCliente.DisplayMember = "NombreCompleto";
            cboCliente.DataSource = _clienteBLL.ObtenerTodos();

            // false = solo estilistas activos
            cboEstilista.DisplayMember = "NombreCompleto";
            cboEstilista.DataSource = _estilistaBLL.ObtenerTodos(false);

            cboServicio.DisplayMember = "Nombre";
            cboServicio.DataSource = _servicioBLL.ObtenerTodos();
        }

        // Llena la tabla según el filtro de estado y el de fecha
        private void CargarCitas()
        {
            EstadoCita? estado = cboFiltroEstado.SelectedItem is EstadoCita elegido
                ? elegido
                : (EstadoCita?)null;

            DateTime? fecha = chkFiltrarFecha.Checked
                ? dtpFiltroFecha.Value.Date
                : (DateTime?)null;

            dgvCitas.DataSource = _citaBLL.ObtenerDetalle(estado, fecha);
            dgvCitas.ClearSelection();
        }

        private void LimpiarAgendar()
        {
            cboCliente.SelectedIndex = -1;
            cboEstilista.SelectedIndex = -1;
            cboServicio.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            dtpHora.Value = DateTime.Today.AddHours(9);
            ActualizarResumen();
        }

        // Muestra el precio y la hora de fin del servicio elegido
        private void ActualizarResumen()
        {
            Servicio? s = cboServicio.SelectedItem as Servicio;

            if (s == null)
            {
                lblPrecio.Text = string.Empty;
                lblHoraFin.Text = string.Empty;
                return;
            }

            DateTime inicio = dtpFecha.Value.Date + dtpHora.Value.TimeOfDay;
            DateTime fin = inicio.AddMinutes(s.DuracionMinutos);

            lblPrecio.Text = "Precio: " + s.Precio.ComoMoneda();
            lblHoraFin.Text = "Termina: " + fin.ToString("h:mm tt", CulturaRD);
        }

        private DetalleCita? ObtenerCitaSeleccionada()
        {
            if (dgvCitas.SelectedRows.Count == 0)
            {
                return null;
            }
            return dgvCitas.SelectedRows[0].DataBoundItem as DetalleCita;
        }

        // Habilita cada botón solo si el ciclo de estados permite ese cambio (regla 4)
        private void ActualizarBotones()
        {
            DetalleCita? cita = ObtenerCitaSeleccionada();

            if (cita == null)
            {
                btnConfirmar.Enabled = false;
                btnCompletar.Enabled = false;
                btnCancelarCita.Enabled = false;
                return;
            }

            btnConfirmar.Enabled = CitaBLL.TransicionPermitida(cita.Estado, EstadoCita.Confirmada);
            btnCompletar.Enabled = CitaBLL.TransicionPermitida(cita.Estado, EstadoCita.Completada);
            btnCancelarCita.Enabled = CitaBLL.TransicionPermitida(cita.Estado, EstadoCita.Cancelada);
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

        // Aplica un cambio de estado a la cita seleccionada y recarga la lista
        private void CambiarEstado(Func<int, string> accion)
        {
            DetalleCita? cita = ObtenerCitaSeleccionada();
            if (cita == null)
            {
                MessageBox.Show("Seleccione una cita de la lista.", "Atención",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string resultado = accion(cita.Cod_Cita);
            MostrarResultado(resultado);

            if (resultado.StartsWith("OK"))
            {
                CargarCitas();
            }
        }

        // ---------------- Agendar ----------------

        private void btnAgendar_Click(object? sender, EventArgs e)
        {
            Cita cita = new Cita
            {
                Cod_Cliente = cboCliente.SelectedItem is Cliente cl ? cl.Cod_Cliente : 0,
                Cod_Estilista = cboEstilista.SelectedItem is Estilista es ? es.Cod_Estilista : 0,
                Cod_Servicio = cboServicio.SelectedItem is Servicio sv ? sv.Cod_Servicio : 0,
                FechaHoraInicio = dtpFecha.Value.Date + dtpHora.Value.TimeOfDay
            };

            string resultado = _citaBLL.Agendar(cita);
            MostrarResultado(resultado);

            if (resultado.StartsWith("OK"))
            {
                CargarCitas();
                LimpiarAgendar();
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarAgendar();
        }

        private void cboServicio_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }
            ActualizarResumen();
        }

        private void dtpHora_ValueChanged(object? sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }
            ActualizarResumen();
        }

        // ---------------- Filtros de la lista ----------------

        private void cboFiltroEstado_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }
            CargarCitas();
        }

        private void chkFiltrarFecha_CheckedChanged(object? sender, EventArgs e)
        {
            dtpFiltroFecha.Enabled = chkFiltrarFecha.Checked;

            if (_cargando)
            {
                return;
            }
            CargarCitas();
        }

        private void dtpFiltroFecha_ValueChanged(object? sender, EventArgs e)
        {
            if (_cargando || !chkFiltrarFecha.Checked)
            {
                return;
            }
            CargarCitas();
        }

        private void dgvCitas_SelectionChanged(object? sender, EventArgs e)
        {
            ActualizarBotones();
        }

        // ---------------- Cambios de estado ----------------

        private void btnConfirmar_Click(object? sender, EventArgs e)
        {
            CambiarEstado(_citaBLL.Confirmar);
        }

        private void btnCompletar_Click(object? sender, EventArgs e)
        {
            DetalleCita? cita = ObtenerCitaSeleccionada();
            if (cita == null)
            {
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Marcar la cita #" + cita.Cod_Cita + " como completada?\nSe generará la comisión del estilista.",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                CambiarEstado(_citaBLL.Completar);
            }
        }

        private void btnCancelarCita_Click(object? sender, EventArgs e)
        {
            DetalleCita? cita = ObtenerCitaSeleccionada();
            if (cita == null)
            {
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea cancelar la cita #" + cita.Cod_Cita + " de " + cita.Cliente + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                CambiarEstado(_citaBLL.Cancelar);
            }
        }
    }
}
