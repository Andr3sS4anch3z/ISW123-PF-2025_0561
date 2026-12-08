using Microsoft.Data.SqlClient;
using Salon_Rosa.Negocios;

namespace ISW123_PF_2025_0561
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            ConexionBLL bll = new ConexionBLL();
            bll.Probar(out string mensaje);
            MessageBox.Show(mensaje);
        }
    }
}
