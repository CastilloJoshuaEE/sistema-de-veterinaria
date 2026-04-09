using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class frmCliente : Form
    {
        private CL_Cliente obj_cliente;
        private CL_Mascota obj_mascota = new CL_Mascota();
        private bool isDarkMode = false;

        public frmCliente(bool darkMode = false)
        {
            InitializeComponent();
            obj_cliente = new CL_Cliente(0, "", "", "", "");
            isDarkMode = darkMode;
            AplicarTema(isDarkMode);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            txtCedulaCliente.KeyPress += ValidarSoloNumeros_KeyPress;
            txtTelefonoCliente.KeyPress += ValidarSoloNumeros_KeyPress;
        }

        private void frmCliente_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarListadoClientes();
            ConfigurarControles();

            dgvMascotas.AutoGenerateColumns = false;
            dgvMascotas.Columns.Add("ID_MASCOTA", "ID");
            dgvMascotas.Columns.Add("NOMBRE", "Nombre");
            dgvMascotas.Columns.Add("ESPECIE", "Especie");
            dgvMascotas.Columns.Add("RAZA", "Raza");
            dgvMascotas.Columns.Add("SEXO", "Sexo");
            dgvMascotas.Columns.Add("FECHA_NACIMIENTO", "Fecha Nac.");
            dgvMascotas.Columns.Add("PESO", "Peso (kg)");

            dgvMascotas.Columns["ID_MASCOTA"].Width = 50;
            dgvMascotas.Columns["NOMBRE"].Width = 100;
            dgvMascotas.Columns["ESPECIE"].Width = 80;
            dgvMascotas.Columns["RAZA"].Width = 100;
            dgvMascotas.Columns["SEXO"].Width = 50;
            dgvMascotas.Columns["FECHA_NACIMIENTO"].Width = 80;
            dgvMascotas.Columns["PESO"].Width = 70;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string cedula = cmbClientes.SelectedValue?.ToString();
            string nombreCliente = txtFiltroNombre.Text.Trim();
            string nombreMascota = txtFiltroMascota.Text.Trim();

            if (!string.IsNullOrEmpty(cedula))
            {
                var dtCliente = obj_cliente.ObtenerClientePorCedula(cedula);
                if (dtCliente.Rows.Count > 0)
                {
                    int idCliente = Convert.ToInt32(dtCliente.Rows[0]["ID_CLIENTE"]);
                    CargarMascotasPorCliente(idCliente);

                    txtIdCliente.Text = dtCliente.Rows[0]["ID_CLIENTE"].ToString();
                    txtCedulaCliente.Text = dtCliente.Rows[0]["CEDULA"].ToString();
                    txtNombreCliente.Text = dtCliente.Rows[0]["NOMBRE"].ToString();
                    txtApellidoCliente.Text = dtCliente.Rows[0]["APELLIDO"].ToString();
                    txtTelefonoCliente.Text = dtCliente.Rows[0]["TELEFONO"].ToString();
                    txtEmailCliente.Text = dtCliente.Rows[0]["CORREO_ELECTRONICO"]?.ToString();
                    txtDireccionCliente.Text = dtCliente.Rows[0]["DIRECCION"]?.ToString();
                }
            }
            else
            {
                BuscarClientesCombinado(nombreCliente, nombreMascota);
            }
        }

        private void CargarMascotasPorCliente(int idCliente)
        {
            var dtMascotas = obj_mascota.ObtenerMascotasPorCliente(idCliente);
            dgvMascotas.Rows.Clear();

            foreach (DataRow row in dtMascotas.Rows)
            {
                dgvMascotas.Rows.Add(
                    row["ID_MASCOTA"],
                    row["NOMBRE"],
                    row["ESPECIE"],
                    row["RAZA"],
                    row["SEXO"],
                    row["FECHA_NACIMIENTO"] != DBNull.Value ? Convert.ToDateTime(row["FECHA_NACIMIENTO"]).ToShortDateString() : "",
                    row["PESO"] != DBNull.Value ? row["PESO"].ToString() : ""
                );
            }
        }

        private void BuscarClientesCombinado(string nombreCliente, string nombreMascota)
        {
            if (!string.IsNullOrEmpty(nombreMascota))
            {
                var dtClientes = obj_cliente.ObtenerClientesPorMascota(nombreMascota, nombreCliente);
                dgvClientes.DataSource = dtClientes;
                dgvMascotas.Rows.Clear();
            }
            else if (!string.IsNullOrEmpty(nombreCliente))
            {
                var dtClientes = obj_cliente.ObtenerClientesPorNombre(nombreCliente);
                dgvClientes.DataSource = dtClientes;
                dgvMascotas.Rows.Clear();
            }
            else
            {
                CargarListadoClientes();
            }
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedValue != null)
            {
                string cedula = cmbClientes.SelectedValue.ToString();
                var dtCliente = obj_cliente.ObtenerClientePorCedula(cedula);

                if (dtCliente.Rows.Count > 0)
                {
                    int idCliente = Convert.ToInt32(dtCliente.Rows[0]["ID_CLIENTE"]);
                    CargarMascotasPorCliente(idCliente);
                }
            }
        }

        private void ConfigurarControles()
        {
            btnNuevo.Enabled = true;
            btnGrabar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void CargarClientes()
        {
            var dtClientes = obj_cliente.ObtenerClientes();
            cmbClientes.DataSource = dtClientes;
            cmbClientes.DisplayMember = "CEDULA";
            cmbClientes.ValueMember = "CEDULA";
            cmbClientes.SelectedIndex = -1;
        }

        private void CargarListadoClientes()
        {
            dgvClientes.DataSource = obj_cliente.ObtenerClientes();
            LimpiarControles();
        }

        private void LimpiarControles()
        {
            txtIdCliente.Text = string.Empty;
            txtCedulaCliente.Text = string.Empty;
            txtNombreCliente.Text = string.Empty;
            txtApellidoCliente.Text = string.Empty;
            txtTelefonoCliente.Text = string.Empty;
            txtEmailCliente.Text = string.Empty;
            txtDireccionCliente.Text = string.Empty;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarControles();
            btnNuevo.Enabled = false;
            btnGrabar.Enabled = true;
            btnEliminar.Enabled = false;
            lblEncabezado.Text = "Nuevo Cliente";
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreCliente.Text.Trim();
            string apellido = txtApellidoCliente.Text.Trim();
            string telefono = txtTelefonoCliente.Text.Trim();
            string email = txtEmailCliente.Text.Trim();
            string cedula = txtCedulaCliente.Text.Trim();
            string direccion = txtDireccionCliente.Text.Trim();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(telefono) ||
                string.IsNullOrEmpty(cedula))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarTelefono(telefono))
            {
                MessageBox.Show("El número de teléfono debe contener exactamente 10 números.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrEmpty(email) && !ValidarCorreo(email))
            {
                MessageBox.Show("El correo electrónico debe contener un '@' y terminar en '.com' o '.ec'.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (int.TryParse(txtIdCliente.Text, out int idCliente) && idCliente > 0)
            {
                // Actualizar cliente existente
                if (obj_cliente.ActualizarCliente(idCliente, cedula, nombre, apellido, telefono, direccion, email))
                {
                    MessageBox.Show("Cliente actualizado con éxito.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarListadoClientes();
                    CargarClientes();
                }
                else
                {
                    MessageBox.Show("Error al actualizar el cliente.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Registrar nuevo cliente
                if (!ValidarCedula(cedula))
                {
                    return;
                }

                if (obj_cliente.RegistrarCliente(cedula, nombre, apellido, telefono, direccion, email))
                {
                    MessageBox.Show("Cliente registrado con éxito.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarListadoClientes();
                    CargarClientes();
                }
                else
                {
                    MessageBox.Show("La cédula que intenta registrar ya existe.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            ConfigurarControles();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtIdCliente.Text, out int idCliente) && idCliente > 0)
            {
                DialogResult confirm = MessageBox.Show("¿Está seguro de eliminar este cliente?",
                    "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (obj_cliente.EliminarCliente(idCliente))
                    {
                        MessageBox.Show("Cliente eliminado con éxito.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarListadoClientes();
                        CargarClientes();
                    }
                    else
                    {
                        MessageBox.Show("No se puede eliminar al cliente porque su información está presente en los archivos históricos de la aplicación veterinaria. Es importante que su registro se mantenga para conservar la integridad de los datos.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            ConfigurarControles();
        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvClientes.SelectedRows[0];
                txtIdCliente.Text = row.Cells["ID_CLIENTE"].Value?.ToString();
                txtCedulaCliente.Text = row.Cells["CEDULA"].Value?.ToString();
                txtNombreCliente.Text = row.Cells["NOMBRE"].Value?.ToString();
                txtApellidoCliente.Text = row.Cells["APELLIDO"].Value?.ToString();
                txtTelefonoCliente.Text = row.Cells["TELEFONO"].Value?.ToString();
                txtEmailCliente.Text = row.Cells["CORREO_ELECTRONICO"].Value?.ToString();
                txtDireccionCliente.Text = row.Cells["DIRECCION"].Value?.ToString();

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

        private bool ValidarTelefono(string telefono)
        {
            return telefono.Length == 10 && telefono.All(char.IsDigit);
        }

        private bool ValidarCorreo(string email)
        {
            return !string.IsNullOrEmpty(email) &&
                   email.Contains("@") &&
                   (email.EndsWith(".com") || email.EndsWith(".ec"));
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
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
            // Limitar a 10 dígitos
            if (txt.Text.Length >= 10)
            {
                e.Handled = true;
            }
        }

        private void txtApellidoCliente_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrarMascota_Click(object sender, EventArgs e)
        {
            frmMascota ventanaMascota = new frmMascota();
            ventanaMascota.ShowDialog();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            CargarClientes();
            CargarListadoClientes();
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }
    }
}