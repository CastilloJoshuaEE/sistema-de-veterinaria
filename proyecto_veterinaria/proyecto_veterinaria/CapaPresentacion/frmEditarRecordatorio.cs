using System;
using System.Windows.Forms;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmEditarRecordatorio : Form
    {
        private readonly int idRecordatorio;

        public string Mensaje { get; private set; }
        public bool Leido { get; private set; }

        public frmEditarRecordatorio(int idRecordatorio, string mensajeActual, bool leido)
        {
            InitializeComponent();
            this.idRecordatorio = idRecordatorio;
            txtMensaje.Text = mensajeActual;
            chkLeido.Checked = leido;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMensaje.Text))
            {
                MessageBox.Show("El mensaje es requerido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Mensaje = txtMensaje.Text;
            Leido = chkLeido.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}