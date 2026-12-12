using System.Globalization;
using Salon_Rosa.Datos;
using Salon_Rosa.Negocios;

namespace ISW123_PF_2025_0561
{
    public partial class frmServicios : Form
    {
        private readonly ServicioBLL _bll = new ServicioBLL();

        public frmServicios()
        {
            InitializeComponent();
        }

        private void frmServicios_Load(object? sender, EventArgs e)
        {
            ConfigurarControles();
            CargarServicios();
            LimpiarCampos();
        }

        private void ConfigurarControles()
        {
            this.Text = "Servicios";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            txtCodigo.ReadOnly = true;
            txtCodigo.TabStop = false;
            txtNombre.MaxLength = 80;

            // Precio: 2 decimales, de 1 a 100,000
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Minimum = 1;
            nudPrecio.Maximum = 100000;
            nudPrecio.Increment = 50;
            nudPrecio.ThousandsSeparator = true;

            // Duración: de 30 a 180 minutos, de 15 en 15 (regla 2)
            nudDuracion.DecimalPlaces = 0;
            nudDuracion.Minimum = ServicioBLL.DuracionMinima;
            nudDuracion.Maximum = ServicioBLL.DuracionMaxima;
            nudDuracion.Increment = 15;

            dgvServicios.ReadOnly = true;
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.AllowUserToDeleteRows = false;
            dgvServicios.MultiSelect = false;
            dgvServicios.RowHeadersVisible = false;
            dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ConfigurarColumnas();
        }

        // Las columnas se definen una sola vez; cada una toma sus datos de una propiedad de Servicio
        private void ConfigurarColumnas()
        {
            dgvServicios.AutoGenerateColumns = false;
            dgvServicios.Columns.Clear();

            dgvServicios.Columns.Add(CrearColumna("Cod_Servicio", "Código", 12));
            dgvServicios.Columns.Add(CrearColumna("Nombre", "Servicio", 38));

            // El precio se muestra en pesos dominicanos (RD$1,500.00)
            DataGridViewTextBoxColumn precio = CrearColumna("Precio", "Precio", 25);
            precio.DefaultCellStyle.Format = "C2";
            precio.DefaultCellStyle.FormatProvider = new CultureInfo("es-DO");
            precio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvServicios.Columns.Add(precio);

            DataGridViewTextBoxColumn duracion = CrearColumna("DuracionMinutos", "Duración (min)", 25);
            duracion.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvServicios.Columns.Add(duracion);
        }

        private DataGridViewTextBoxColumn CrearColumna(string propiedad, string titulo, float peso)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = propiedad,   // propiedad de Servicio de donde salen los datos
                HeaderText = titulo,
                Name = propiedad,
                FillWeight = peso
            };
        }

        // Llena la tabla con los servicios que coinciden con el buscador (vacío = todos)
        private void CargarServicios()
        {
            dgvServicios.DataSource = _bll.Buscar(txtBuscar.Text);
            dgvServicios.ClearSelection();
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            nudPrecio.Value = nudPrecio.Minimum;
            nudDuracion.Value = 60;
            dgvServicios.ClearSelection();
            EstablecerModoEdicion(false);
        }

        // Con un servicio seleccionado el botón dice "Actualizar" y se habilita Eliminar
        private void EstablecerModoEdicion(bool editando)
        {
            btnGuardar.Text = editando ? "Actualizar" : "Guardar";
            btnEliminar.Enabled = editando;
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

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            Servicio s = new Servicio
            {
                Nombre = txtNombre.Text,
                Precio = nudPrecio.Value,
                DuracionMinutos = (int)nudDuracion.Value
            };

            string resultado;

            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                resultado = _bll.Registrar(s);
            }
            else
            {
                s.Cod_Servicio = int.Parse(txtCodigo.Text);
                resultado = _bll.Actualizar(s);
            }

            MostrarResultado(resultado);

            if (resultado.StartsWith("OK"))
            {
                CargarServicios();
                LimpiarCampos();
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea eliminar el servicio " + txtNombre.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            string resultado = _bll.Eliminar(int.Parse(txtCodigo.Text));
            MostrarResultado(resultado);

            if (resultado.StartsWith("OK"))
            {
                CargarServicios();
                LimpiarCampos();
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            txtBuscar.Clear();
            LimpiarCampos();
        }

        private void txtBuscar_TextChanged(object? sender, EventArgs e)
        {
            CargarServicios();
        }

        // Al hacer clic en una fila, sus datos pasan a los campos para poder editarlos
        private void dgvServicios_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;   // clic en el encabezado
            }

            Servicio? s = dgvServicios.Rows[e.RowIndex].DataBoundItem as Servicio;
            if (s == null)
            {
                return;
            }

            txtCodigo.Text = s.Cod_Servicio.ToString();
            txtNombre.Text = s.Nombre;

            // Math.Clamp evita un error si el valor guardado queda fuera de los límites del control
            nudPrecio.Value = Math.Clamp(s.Precio, nudPrecio.Minimum, nudPrecio.Maximum);
            nudDuracion.Value = Math.Clamp(s.DuracionMinutos, (int)nudDuracion.Minimum, (int)nudDuracion.Maximum);

            EstablecerModoEdicion(true);
        }
    }
}
