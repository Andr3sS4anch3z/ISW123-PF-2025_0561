using System;
using Salon_Rosa.Datos;
using Salon_Rosa.Negocios;

namespace ISW123_PF_2025_0561
{
    public partial class frmClientes : Form
    {
        private readonly ClienteBLL _bll = new ClienteBLL();

        public frmClientes()
        {

            InitializeComponent();
        }

        // Propiedades que normalmente se ponen en el diseñador
        private void ConfigurarControles()
        {
            this.Text = "Clientes";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            txtCodigo.ReadOnly = true;
            txtCodigo.TabStop = false;
            txtNombre.MaxLength = 50;
            txtApellido.MaxLength = 50;
            txtTelefono.MaxLength = 14;

            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.MultiSelect = false;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ConfigurarColumnas();
        }

        // Las columnas se definen una sola vez; cada una toma sus datos de una propiedad de Cliente
        private void ConfigurarColumnas()
        {
            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.Columns.Clear();

            dgvClientes.Columns.Add(CrearColumna("Cod_Cliente", "Código", 12));
            dgvClientes.Columns.Add(CrearColumna("Nombre", "Nombre", 25));
            dgvClientes.Columns.Add(CrearColumna("Apellido", "Apellido", 25));
            dgvClientes.Columns.Add(CrearColumna("Telefono", "Teléfono", 20));

            DataGridViewTextBoxColumn fecha = CrearColumna("FechaRegistro", "Registro", 18);
            fecha.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvClientes.Columns.Add(fecha);
        }

        private DataGridViewTextBoxColumn CrearColumna(string propiedad, string titulo, float peso)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = propiedad,   // propiedad de Cliente de donde salen los datos
                HeaderText = titulo,
                Name = propiedad,
                FillWeight = peso
            };
        }

        // Llena la tabla con los clientes que coinciden con el buscador (vacío = todos)
        private void CargarClientes()
        {
            dgvClientes.DataSource = _bll.Buscar(txtBuscar.Text);
            dgvClientes.ClearSelection();
        }

        private void EstablecerModoEdicion(bool editando)
        {
            btnGuardar.Text = editando ? "Actualizar" : "Guardar";
            btnEliminar.Enabled = editando;
        }


        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            lblFechaRegistro.Text = string.Empty;
            dgvClientes.ClearSelection();
            EstablecerModoEdicion(false);
        }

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

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            ConfigurarControles();
            CargarClientes();
            LimpiarCampos();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Cliente c = new Cliente
            {
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                Telefono = txtTelefono.Text
            };

            string resultado;

            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                resultado = _bll.Registrar(c);
            }
            else
            {
                c.Cod_Cliente = int.Parse(txtCodigo.Text);
                resultado = _bll.Actualizar(c);
            }

            MostrarResultado(resultado);

            if (resultado.StartsWith("OK"))
            {
                CargarClientes();
                LimpiarCampos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
       "¿Desea eliminar a " + txtNombre.Text + " " + txtApellido.Text + "?",
       "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            string resultado = _bll.Eliminar(int.Parse(txtCodigo.Text));
            MostrarResultado(resultado);

            if (resultado.StartsWith("OK"))
            {
                CargarClientes();
                LimpiarCampos();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            LimpiarCampos();
        }

        private void lblFechaRegistro_Click(object sender, EventArgs e)
        {

        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;   // clic en el encabezado
            }

            Cliente? c = dgvClientes.Rows[e.RowIndex].DataBoundItem as Cliente;
            if (c == null)
            {
                return;
            }

            txtCodigo.Text = c.Cod_Cliente.ToString();
            txtNombre.Text = c.Nombre;
            txtApellido.Text = c.Apellido;
            txtTelefono.Text = c.Telefono;
            lblFechaRegistro.Text = "Registrado el " + c.FechaRegistro.ToString("dd/MM/yyyy");
            EstablecerModoEdicion(true);
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarClientes();
        }
    }
}
