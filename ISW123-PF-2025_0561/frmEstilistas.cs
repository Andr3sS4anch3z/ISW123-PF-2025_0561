using Salon_Rosa.Datos;
using Salon_Rosa.Negocios;

namespace ISW123_PF_2025_0561
{
    public partial class frmEstilistas : Form
    {
        private readonly EstilistasBLL _bll = new EstilistasBLL();
        public frmEstilistas()
        {
            InitializeComponent();
        }

        

        private DataGridViewTextBoxColumn CrearColumna(string propiedad, string titulo, float peso)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = propiedad,   // propiedad de Estilista de donde salen los datos
                HeaderText = titulo,
                Name = propiedad,
                FillWeight = peso
            };
        }

        private void ConfigurarColumnas()
        {
            dgvEstilistas.AutoGenerateColumns = false;
            dgvEstilistas.Columns.Clear();

            dgvEstilistas.Columns.Add(CrearColumna("Cod_Estilista", "Código", 12));
            dgvEstilistas.Columns.Add(CrearColumna("Nombre", "Nombre", 25));
            dgvEstilistas.Columns.Add(CrearColumna("Apellido", "Apellido", 25));
            dgvEstilistas.Columns.Add(CrearColumna("Telefono", "Teléfono", 22));

            // Activo es un bool, así que se muestra como casilla
            dgvEstilistas.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Activo",
                HeaderText = "Activo",
                Name = "Activo",
                FillWeight = 12
            });
        }
        private void ConfigurarControles()
        {
            this.Text = "Estilistas";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            txtCodigo.ReadOnly = true;
            txtCodigo.TabStop = false;
            txtNombre.MaxLength = 50;
            txtApellido.MaxLength = 50;
            txtTelefono.MaxLength = 14;

            dgvEstilistas.ReadOnly = true;
            dgvEstilistas.AllowUserToAddRows = false;
            dgvEstilistas.AllowUserToDeleteRows = false;
            dgvEstilistas.MultiSelect = false;
            dgvEstilistas.RowHeadersVisible = false;
            dgvEstilistas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstilistas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ConfigurarColumnas();
        }

        private void CargarEstilistas()
        {
            dgvEstilistas.DataSource = _bll.Buscar(txtBuscar.Text, chkMostrarInactivos.Checked);
            dgvEstilistas.ClearSelection();
        }

        private void EstablecerModoEdicion(bool editando)
        {
            btnGuardar.Text = editando ? "Actualizar" : "Guardar";
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            chkActivo.Checked = true;
            dgvEstilistas.ClearSelection();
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

        private void frmEstilistas_Load(object sender, EventArgs e)
        {
            ConfigurarControles();
            CargarEstilistas();
            LimpiarCampos();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Estilista est = new Estilista
            {
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                Telefono = txtTelefono.Text,
                Activo = chkActivo.Checked
            };

            string resultado;

            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                resultado = _bll.Registrar(est);
            }
            else
            {
                est.Cod_Estilista = int.Parse(txtCodigo.Text);
                resultado = _bll.Actualizar(est);
            }

            MostrarResultado(resultado);

            if (resultado.StartsWith("OK"))
            {
                CargarEstilistas();
                LimpiarCampos();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            LimpiarCampos();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarEstilistas();
        }

        private void chkMostrarInactivos_CheckedChanged(object sender, EventArgs e)
        {
            CargarEstilistas();
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;   // clic en el encabezado
            }

            Estilista? est = dgvEstilistas.Rows[e.RowIndex].DataBoundItem as Estilista;
            if (est == null)
            {
                return;
            }

            txtCodigo.Text = est.Cod_Estilista.ToString();
            txtNombre.Text = est.Nombre;
            txtApellido.Text = est.Apellido;
            txtTelefono.Text = est.Telefono;
            chkActivo.Checked = est.Activo;
            EstablecerModoEdicion(true);
        }
    
    }
}
