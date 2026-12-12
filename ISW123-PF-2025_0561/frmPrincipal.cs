using Salon_Rosa.Negocios;

namespace ISW123_PF_2025_0561
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();

            // Suscriptor 1 del evento: muestra los avisos en lstAvisos
            CitaBLL.EstadoCambiado += CitaBLL_EstadoCambiado;
            this.FormClosed += frmPrincipal_FormClosed;

            // Suscriptor 2: guarda en un archivo las citas completadas o canceladas
            RegistroCitas.Iniciar();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            ConexionBLL bll = new ConexionBLL();
            if (!bll.Probar(out string mensaje))
            {
                MessageBox.Show(mensaje, "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Se ejecuta cada vez que una cita cambia de estado, desde cualquier formulario
        private void CitaBLL_EstadoCambiado(object sender, CambioEstadoEventArgs e)
        {
            lstAvisos.Items.Insert(0, e.Mensaje);
        }

        // El evento es static, así que se deja de escuchar al cerrar el formulario
        private void frmPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            CitaBLL.EstadoCambiado -= CitaBLL_EstadoCambiado;
        }

        // Abre un formulario como ventana modal y lo libera al cerrarlo
        private void AbrirFormulario(Form formulario)
        {
            formulario.ShowDialog(this);
            formulario.Dispose();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmClientes());
        }

        private void btnCitas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmCitas());
        }

        private void btnEstilistas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmEstilistas());
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmReportes());
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmServicios());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
          "¿Desea salir del sistema?", "El Salón de Rosa",
          MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
