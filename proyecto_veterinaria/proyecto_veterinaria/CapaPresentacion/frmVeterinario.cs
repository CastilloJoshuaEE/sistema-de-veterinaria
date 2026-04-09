using CapaNegocio;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace proyecto_veterinaria.CapaPresentacion {
    public partial class frmVeterinario : Form
    {
        private CL_Veterinario obj_veterinario;
        private bool isDarkMode = false;

        public frmVeterinario(bool darkMode = false)
        {
            InitializeComponent();
            obj_veterinario = new CL_Veterinario(0, "", "", "", "");
            isDarkMode = darkMode;
            AplicarTema(isDarkMode);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            txtCedulaVeterinario.KeyPress += ValidarSoloNumeros_KeyPress;
            txtTelefonoVeterinario.KeyPress += ValidarSoloNumeros_KeyPress;
            txtPagoMensual.KeyPress += ValidarSoloNumeros_KeyPress;

        }

        private void frmVeterinario_Load(object sender, EventArgs e)
        {
            CargarEspecialidades();
            CargarVeterinarios();
            ConfigurarControles();
        }
        private void CargarEspecialidades()
        {
            cmbEspecialidad.DataSource = obj_veterinario.ObtenerTodasEspecialidades();
            cmbEspecialidad.DisplayMember = "Nombre";
            cmbEspecialidad.ValueMember = "ID";
        }

        private void CargarVeterinarios()
        {
            dgvVeterinarios.DataSource = obj_veterinario.ObtenerVeterinarios();
            ConfigurarColumnasDataGridView();
            LimpiarControles();
        }
        private void ConfigurarColumnasDataGridView()
        {
            if (dgvVeterinarios.Columns.Count > 0)
            {
                dgvVeterinarios.Columns["ID_VETERINARIO"].Visible = false;

                dgvVeterinarios.Columns["PAGO_MENSUAL"].DefaultCellStyle.Format = "C2";
                dgvVeterinarios.Columns["PAGO_MENSUAL"].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-US");
            }
        }
        private void LimpiarControles()
        {
            txtIdVeterinario.Text = string.Empty;
            txtCedulaVeterinario.Text = string.Empty;
            txtNombreVeterinario.Text = string.Empty;
            txtApellidoVeterinario.Text = string.Empty;
            txtTelefonoVeterinario.Text = string.Empty;
            txtEmailVeterinario.Text = string.Empty;
            txtDireccionVeterinario.Text = string.Empty;
            cmbEspecialidad.SelectedIndex = 0;
        }

        private void ConfigurarControles()
        {
            btnNuevo.Enabled = true;
            btnGrabar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarControles();
            btnNuevo.Enabled = false;
            btnGrabar.Enabled = true;
            btnEliminar.Enabled = false;
            lblEncabezado.Text = "Nuevo Veterinario";
            txtCedulaVeterinario.Focus();
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            string nombre = txtNombreVeterinario.Text.Trim();
            string apellido = txtApellidoVeterinario.Text.Trim();
            string telefono = txtTelefonoVeterinario.Text.Trim();
            string email = txtEmailVeterinario.Text.Trim();
            string cedula = txtCedulaVeterinario.Text.Trim();
            string direccion = txtDireccionVeterinario.Text.Trim();
            decimal pagoMensual = decimal.Parse(txtPagoMensual.Text);
 
            // Obtener el ID de la especialidad seleccionada
            int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);

            if (int.TryParse(txtIdVeterinario.Text, out int idVeterinario) && idVeterinario > 0)
            {
                // Actualizar veterinario existente
                if (obj_veterinario.ActualizarVeterinario(idVeterinario, cedula, nombre, apellido, telefono,
                    idEspecialidad, pagoMensual, direccion, email))
                {
                    MessageBox.Show("Veterinario actualizado con éxito.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarVeterinarios();
                }
                else
                {
                    MessageBox.Show("Error al actualizar el veterinario.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Registrar nuevo veterinario
                if (!ValidarCedula(cedula))
                    return;

                if (obj_veterinario.RegistrarVeterinario(cedula, nombre, apellido, telefono,
                    idEspecialidad, pagoMensual, direccion, email))
                {
                    MessageBox.Show("Veterinario registrado con éxito.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarVeterinarios();
                }
                else
                {
                    MessageBox.Show("La cédula que intenta registrar ya existe.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            ConfigurarControles();
        }
        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtNombreVeterinario.Text) ||
                string.IsNullOrEmpty(txtTelefonoVeterinario.Text) ||
                string.IsNullOrEmpty(txtCedulaVeterinario.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;

        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtIdVeterinario.Text, out int idVeterinario) && idVeterinario > 0)
            {
                DialogResult confirm = MessageBox.Show("¿Está seguro de eliminar este veterinario?",
                    "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (obj_veterinario.EliminarVeterinario(idVeterinario))
                    {
                        MessageBox.Show("Veterinario eliminado con éxito.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarVeterinarios();
                    }
                    else
                    {
                        MessageBox.Show("Veterinario eliminado con éxito.", "Éxito",
                                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarVeterinarios();
                    }
                }
            }

            ConfigurarControles();
        }

        private void dgvVeterinarios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVeterinarios.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvVeterinarios.SelectedRows[0];
                txtIdVeterinario.Text = row.Cells["ID_VETERINARIO"].Value?.ToString();
                txtCedulaVeterinario.Text = row.Cells["CEDULA"].Value?.ToString();
                txtNombreVeterinario.Text = row.Cells["NOMBRE"].Value?.ToString();
                txtApellidoVeterinario.Text = row.Cells["APELLIDO"].Value?.ToString();
                txtTelefonoVeterinario.Text = row.Cells["TELEFONO"].Value?.ToString();
                txtEmailVeterinario.Text = row.Cells["CORREO_ELECTRONICO"].Value?.ToString();
                txtDireccionVeterinario.Text = row.Cells["DIRECCION"].Value?.ToString();
                txtPagoMensual.Text = Convert.ToDecimal(row.Cells["PAGO_MENSUAL"].Value).ToString("0.00");

                // Establecer la especialidad en el ComboBox
                if (dgvVeterinarios.Columns.Contains("ID_ESPECIALIDAD") && row.Cells["ID_ESPECIALIDAD"].Value != null)
                {
                    int idEspecialidad = Convert.ToInt32(row.Cells["ID_ESPECIALIDAD"].Value);
                    cmbEspecialidad.SelectedValue = idEspecialidad;
                }

                btnNuevo.Enabled = true;
                btnGrabar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }

        private bool ValidarCedula(string cedula)
        {
            if (cedula.Length != 10 || !cedula.All(char.IsDigit))
            {
                MessageBox.Show("La cédula debe contener exactamente 10 números.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool ValidarCorreo(string email)
        {
            return !string.IsNullOrEmpty(email) &&
                   email.Contains("@") &&
                   (email.EndsWith(".com") || email.EndsWith(".ec"));
        }

        private void ValidarSoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            if (txt.Text.Length >= 10)
            {
                e.Handled = true;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtFiltro.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                CargarVeterinarios();
                return;
            }

            if (rbNombre.Checked)
            {
                dgvVeterinarios.DataSource = obj_veterinario.ObtenerVeterinariosPorNombre(filtro);
            }
            else if (rbEspecialidad.Checked)
            {
                dgvVeterinarios.DataSource = obj_veterinario.ObtenerVeterinariosPorEspecialidad(filtro);
            }
            else if (rbCedula.Checked)
            {
                var dt = obj_veterinario.ObtenerVeterinarioPorCedula(filtro);
                if (dt.Rows.Count > 0)
                {
                    dgvVeterinarios.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("No se encontró un veterinario con esa cédula.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtFiltro.Text = string.Empty;
            CargarVeterinarios();
        }

        public void AplicarTema(bool isDarkMode)
        {
            this.isDarkMode = isDarkMode;
            this.BackColor = isDarkMode ? Color.FromArgb(45, 45, 48) : Color.White;

            foreach (Control ctrl in this.Controls)
            {
                CambiarColoresControles(ctrl, isDarkMode);
            }
        }

        private void CambiarColoresControles(Control control, bool isDarkMode)
        {
            if (control is Label lbl)
            {
                lbl.ForeColor = isDarkMode ? Color.White : Color.Black;
            }
            else if (control is GroupBox groupBox)
            {
                groupBox.ForeColor = isDarkMode ? Color.White : Color.Black;
                foreach (Control child in groupBox.Controls)
                {
                    CambiarColoresControles(child, isDarkMode);
                }
            }
            else if (control is TextBox textBox)
            {
                textBox.BackColor = isDarkMode ? Color.FromArgb(30, 30, 30) : Color.White;
                textBox.ForeColor = isDarkMode ? Color.White : Color.Black;
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.BackColor = isDarkMode ? Color.FromArgb(30, 30, 30) : Color.White;
                comboBox.ForeColor = isDarkMode ? Color.White : Color.Black;
            }
            else if (control is DataGridView dgv)
            {
                dgv.BackgroundColor = isDarkMode ? Color.FromArgb(45, 45, 48) : Color.White;
                dgv.DefaultCellStyle.BackColor = isDarkMode ? Color.FromArgb(45, 45, 48) : Color.White;
                dgv.DefaultCellStyle.ForeColor = isDarkMode ? Color.White : Color.Black;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = isDarkMode ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = isDarkMode ? Color.White : Color.Black;
            }
            else if (control is Button btn)
            {
                btn.BackColor = isDarkMode ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
                btn.ForeColor = isDarkMode ? Color.White : Color.Black;
            }

            if (control.HasChildren)
            {
                foreach (Control child in control.Controls)
                {
                    CambiarColoresControles(child, isDarkMode);
                }
            }
        }

        private void cmbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPagoMensual_TextChanged(object sender, EventArgs e)
        {

        }
    }
}