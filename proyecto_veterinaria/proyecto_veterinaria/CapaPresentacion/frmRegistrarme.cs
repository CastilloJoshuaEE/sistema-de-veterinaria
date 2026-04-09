using System;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class frmRegistrarme : Form
    {
        private CL_Login objLogin = new CL_Login();

        public frmRegistrarme()
        {
            InitializeComponent();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                string usuario = txtUser.Text.Trim();
                string password = txtPass.Text.Trim();
                string confirmPassword = txtConfirmarPass.Text.Trim();
                string correo = txtCorreo.Text.Trim();

                // Validaciones
                if (string.IsNullOrEmpty(usuario))
                    throw new Exception("El nombre de usuario es requerido");

                if (string.IsNullOrEmpty(password))
                    throw new Exception("La contraseña es requerida");

                if (password.Length < 6)
                    throw new Exception("La contraseña debe tener al menos 6 caracteres");

                if (password != confirmPassword)
                    throw new Exception("Las contraseñas no coinciden");

                if (string.IsNullOrEmpty(correo) || !correo.Contains("@"))
                    throw new Exception("Ingrese un correo electrónico válido");

                // Verificar si el usuario ya existe
                if (objLogin.ExisteUsuario(usuario))
                {
                    MessageBox.Show("El nombre de usuario ya está en uso", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Registrar el usuario
                bool resultado = objLogin.RegistrarUsuario(usuario, password, correo);

                if (resultado)
                {
                    MessageBox.Show("Usuario registrado exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el usuario", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void frmRegistrarme_Load(object sender, EventArgs e)
        {
            // Establecer el foco en el primer campo
            txtUser.Focus();
        }

        private void txtUser_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo caracteres alfanuméricos
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCorreo_Leave(object sender, EventArgs e)
        {
            // Validación básica de correo
            if (!string.IsNullOrEmpty(txtCorreo.Text) && !txtCorreo.Text.Contains("@"))
            {
                MessageBox.Show("Ingrese un correo electrónico válido", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCorreo.Focus();
            }
        }
    }
}