using CapaNegocio;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class frmLogin : Form
    {
        public string NombreUsuario { get; private set; }
        public int IdUsuario { get; private set; }

        private CL_Login obj_login = new CL_Login();
        public event EventHandler LoginExitoso;

        public frmLogin()
        {
            InitializeComponent();
            this.Load += frmLogin_Load;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            CargarImagenes();
        }

        private void CargarImagenes()
        {
            try
            {
                // Cargar imagen de usuario
                string userImagePath = Path.Combine(Application.StartupPath, "Resources", "user.png");
                if (File.Exists(userImagePath))
                {
                    pictureBox1.Image = Image.FromFile(userImagePath);
                }
                else
                {
                    MessageBox.Show("No se encontró la imagen de usuario.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Cargar imagen de cerrar
                string closeImagePath = Path.Combine(Application.StartupPath, "Resources", "closed.png");
                if (File.Exists(closeImagePath))
                {
                    cerrar.Image = Image.FromFile(closeImagePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar imágenes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void user_Enter(object sender, EventArgs e)
        {
            if (user.Text == "Ingrese su usuario")
            {
                user.Text = "";
                user.ForeColor = Color.Black;
            }
        }

        private void user_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(user.Text))
            {
                user.Text = "Ingrese su usuario";
                user.ForeColor = Color.Gray;
            }
        }

        private void pass_Enter(object sender, EventArgs e)
        {
            if (pass.Text == "Ingrese su contraseña")
            {
                pass.Text = "";
                pass.UseSystemPasswordChar = true;
                pass.ForeColor = Color.Black;
            }
        }

        private void pass_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(pass.Text))
            {
                pass.Text = "Ingrese su contraseña";
                pass.UseSystemPasswordChar = false;
                pass.ForeColor = Color.Gray;
            }
        }

        private void checkBox_mostrar_CheckedChanged(object sender, EventArgs e)
        {
            pass.UseSystemPasswordChar = !checkBox_mostrar.Checked;
        }

        private async void ingresar_Click(object sender, EventArgs e)
        {
            try
            {
                string usuario = user.Text.Trim();
                string contrasena = pass.Text.Trim();

                if (usuario == "Ingrese su usuario" || string.IsNullOrEmpty(usuario) ||
                    contrasena == "Ingrese su contraseña" || string.IsNullOrEmpty(contrasena))
                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (obj_login.ValidarCredenciales(usuario, contrasena))
                {
                    DataTable dtUsuario = obj_login.ObtenerUsuario(usuario);
                    NombreUsuario = dtUsuario.Rows[0]["NOMBRE_USUARIO"].ToString();
                    IdUsuario = Convert.ToInt32(dtUsuario.Rows[0]["ID_USUARIO"]);

                    // GENERAR Y MOSTRAR RECORDATORIOS AL INICIAR SESIÓN
                    CL_Recordatorio objRecordatorio = new CL_Recordatorio();
                    objRecordatorio.GenerarRecordatoriosPendientes(IdUsuario);
                    var pendientes = objRecordatorio.ObtenerRecordatoriosPendientes(IdUsuario);

                    foreach (var rec in pendientes)
                    {
                        using (frmNotificacion noti = new frmNotificacion(rec))
                        {
                            noti.ShowDialog();

                            // Si el usuario cerró la notificación (no con el botón Aceptar)
                            if (noti.DialogResult != DialogResult.OK)
                            {
                                // Incrementar contador solo si no se marcó como leído
                                objRecordatorio.IncrementarContador(rec.Id);

                                // Si llegó a 3, marcar como leído automáticamente
                                if (objRecordatorio.ObtenerContador(rec.Id) >= 3)
                                {
                                    objRecordatorio.MarcarComoLeido(rec.Id);
                                }
                            }
                        }
                    }

                    LoginExitoso?.Invoke(this, new LoginExitosoEventArgs(NombreUsuario, IdUsuario));
                }

                else if (!obj_login.ExisteUsuario(usuario))
                {
                    MessageBox.Show("Usuario no encontrado. Por favor, regístrese.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Contraseña incorrecta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar sesión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void regis_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmRegistrarme registroForm = new frmRegistrarme())
            {
                registroForm.ShowDialog();
            }
            this.Show();
        }

        private void cerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Evento vacío necesario para el PictureBox
        }
        public class LoginExitosoEventArgs : EventArgs
        {
            public string NombreUsuario { get; }
            public int IdUsuario { get; }

            public LoginExitosoEventArgs(string nombreUsuario, int idUsuario)
            {
                NombreUsuario = nombreUsuario;
                IdUsuario = idUsuario;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmRegistrarme registroForm = new frmRegistrarme())
            {
                registroForm.ShowDialog();
            }
            this.Show();
        }
    }


}