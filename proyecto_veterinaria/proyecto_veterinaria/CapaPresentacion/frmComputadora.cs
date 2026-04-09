using CapaPresentacion;
using System;
using System.Windows.Forms;
using System.IO;
using System.Drawing;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmComputadora : Form
    {
        public frmComputadora()
        {
            InitializeComponent();
            this.Load += frmComputadora_Load;

            // Cargar background desde carpeta Resources
            string imgPath = Path.Combine(Application.StartupPath, "Resources", "computadora.png");
            if (File.Exists(imgPath))
                this.BackgroundImage = Image.FromFile(imgPath);
            else
                MessageBox.Show($"No se encontró '{imgPath}'", "Recurso faltante",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void frmComputadora_Load(object sender, EventArgs e)
        {
        }

        private void AbrirLogin()
        {
            frmLogin login = new frmLogin();
            login.StartPosition = FormStartPosition.CenterScreen;
            login.LoginExitoso += Login_LoginExitoso;
            login.ShowDialog(); // Modal
        }


        private void btnAppIcon_Click(object sender, EventArgs e)
        {
            AbrirLogin();
        }

        private void Login_LoginExitoso(object sender, EventArgs e)
        {
            ((Form)sender).Close();

            var sistema = new FrmSistema
            {
                StartPosition = FormStartPosition.CenterScreen
            };

            sistema.ShowDialog(); // Modal
        }

        private void frmComputadora_Load_1(object sender, EventArgs e)
        {

        }

        private void btnApagarComputadora_Click(object sender, EventArgs e)
        {
          DialogResult dialogResult = MessageBox.Show(
            "¿Estás seguro de que quieres apagar la computadora?",
            "Apagar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
