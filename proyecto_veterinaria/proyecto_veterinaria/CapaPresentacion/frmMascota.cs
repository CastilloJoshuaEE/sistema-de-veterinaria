using CapaNegocio;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class frmMascota : Form
    {
        private CL_Mascota objMascota = new CL_Mascota();
        private CL_Cliente objCliente = new CL_Cliente();
        private DataTable dtClientes;
        private bool esNuevo = false;

        public frmMascota()
        {
            InitializeComponent();
            txtPeso.KeyPress += txtPeso_KeyPress;
        }

        private void frmMascota_Load(object sender, EventArgs e)
        {
            try
            {
                CargarClientes();
                ConfigurarControles();
                dgvMascotas.DataSource = objMascota.ObtenerMascotasPorCliente(0);
                groupBox3.Visible = false;
                btnGuardarFicha.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el formulario: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarClientes()
        {
            dtClientes = objCliente.ObtenerClientes();
            cmbClientes.DataSource = dtClientes;
            cmbClientes.DisplayMember = "CEDULA";
            cmbClientes.ValueMember = "id_cliente";
            cmbClientes.SelectedIndex = -1;
        }

        private void ConfigurarControles()
        {
            btnGrabar.Enabled = false;
            btnEliminar.Enabled = false;
            btnActualizar.Enabled = false;
            btnGuardarFicha.Enabled = false;
            LimpiarControles();
        }

        private void CargarMascotas()
        {
            try
            {
                int idCliente;

                if (cmbClientes.SelectedValue is DataRowView drv)
                {
                    idCliente = Convert.ToInt32(drv["id_cliente"]);
                }
                else if (cmbClientes.SelectedValue != null)
                {
                    idCliente = Convert.ToInt32(cmbClientes.SelectedValue);
                }
                else
                {
                    dgvMascotas.DataSource = null;
                    return;
                }

                objMascota.IdCliente = idCliente;
                dgvMascotas.DataSource = objMascota.ObtenerMascotasPorCliente(idCliente);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar las mascotas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LimpiarControles()
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtEspecie.Text = "";
            txtRaza.Text = "";
            cmbSexo.SelectedIndex = -1;
            dtpFechaNacimiento.Value = DateTime.Today;
            txtPeso.Text = "";
            txtColor.Text = "";
            txtFoto.Text = "";
            picFoto.Image = null;
            txtAlergias.Text = "";
            txtEnfermedades.Text = "";
            txtObservaciones.Text = "";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                esNuevo = true;
                LimpiarControles();
                btnGrabar.Enabled = true;
                btnEliminar.Enabled = false;
                btnActualizar.Enabled = false;
                btnNuevo.Enabled = false;
                btnGuardarFicha.Enabled = false;
                groupBox3.Visible = false;
                lblEncabezado.Text = "Nueva Mascota";
                cmbClientes.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al preparar nuevo registro: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSubirFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Seleccionar foto de la mascota";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] imageBytes = File.ReadAllBytes(openFileDialog.FileName);
                        objMascota.FotoBytes = imageBytes;

                        using (MemoryStream ms = new MemoryStream(imageBytes))
                        {
                            picFoto.Image = Image.FromStream(ms);
                        }

                        txtFoto.Text = openFileDialog.FileName;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar la imagen: {ex.Message}", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            try
            {
                objMascota.IdCliente = Convert.ToInt32(cmbClientes.SelectedValue);
                objMascota.Nombre = txtNombre.Text;
                objMascota.Especie = txtEspecie.Text;
                objMascota.Raza = txtRaza.Text;
                objMascota.Sexo = cmbSexo.Text[0];
                objMascota.FechaNacimiento = dtpFechaNacimiento.Value;
                objMascota.Peso = decimal.Parse(txtPeso.Text);
                objMascota.Color = txtColor.Text;

                if (esNuevo)
                {
                    int idMascota = objMascota.InsertarMascota();
                    if (idMascota > 0)
                    {
                        MessageBox.Show("Mascota registrada correctamente", "Éxito",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtId.Text = idMascota.ToString();
                        CargarMascotas();
                    }
                }
                else
                {
                    if (objMascota.ActualizarMascota())
                    {

                        MessageBox.Show("Mascota actualizada correctamente", "Éxito",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarMascotas();
                    }
                }

                CargarMascotas();
                ConfigurarControles();
                lblEncabezado.Text = "Gestión de Mascotas";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar los datos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarDatos()
        {
            if (cmbClientes.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cliente", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre de la mascota", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEspecie.Text))
            {
                MessageBox.Show("Ingrese la especie de la mascota", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbSexo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el sexo de la mascota", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPeso.Text) || !decimal.TryParse(txtPeso.Text, out _))
            {
                MessageBox.Show("Ingrese un valor numérico válido para el peso", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPeso.Text, out decimal peso) || peso < 0 || peso > 999.99m)
            {
                MessageBox.Show("Ingrese un peso válido (hasta 999.99)", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione una mascota primero", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                objMascota.IdCliente = Convert.ToInt32(cmbClientes.SelectedValue);
                objMascota.Nombre = txtNombre.Text;
                objMascota.Especie = txtEspecie.Text;
                objMascota.Raza = txtRaza.Text;
                objMascota.Sexo = cmbSexo.Text[0];
                objMascota.FechaNacimiento = dtpFechaNacimiento.Value;
                objMascota.Peso = decimal.Parse(txtPeso.Text);
                objMascota.Color = txtColor.Text;

                if (objMascota.ActualizarMascota())
                {
                    MessageBox.Show("Mascota actualizada correctamente", "Éxito",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarMascotas();
                    ConfigurarControles();
                    lblEncabezado.Text = "Gestión de Mascotas";
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar la mascota", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar los datos: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione una mascota primero", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar esta mascota?", "Confirmación",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (objMascota.EliminarMascota())
                    {
                        MessageBox.Show("Mascota eliminada correctamente", "Éxito",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarMascotas();
                        ConfigurarControles();
                        groupBox3.Visible = false;
                    }
                    else
                    {
                        MessageBox.Show("No se puede eliminar a la mascota porque su información está presente en los archivos históricos de la aplicación veterinaria. Es importante que su registro se mantenga para conservar la integridad de los datos.", "Error",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se puede eliminar a la mascota porque su información está presente en los archivos históricos de la aplicación veterinaria. Es importante que su registro se mantenga para conservar la integridad de los datos.: {ex.Message}", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGuardarFicha_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione una mascota primero", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idMascota = Convert.ToInt32(txtId.Text);
                DataTable mascota = objMascota.ObtenerMascotaPorId(idMascota);

                if (mascota == null || mascota.Rows.Count == 0)
                {
                    MessageBox.Show("La mascota seleccionada no existe", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool resultado = objMascota.ActualizarFichaMedica(
                    idMascota,
                    string.IsNullOrWhiteSpace(txtAlergias.Text) ? null : txtAlergias.Text,
                    string.IsNullOrWhiteSpace(txtEnfermedades.Text) ? null : txtEnfermedades.Text,
                    string.IsNullOrWhiteSpace(txtObservaciones.Text) ? null : txtObservaciones.Text);

                if (resultado)
                {
                    MessageBox.Show("Ficha médica guardada correctamente", "Éxito",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarFichaMedica(idMascota);
                }
                else
                {
                    MessageBox.Show("No se pudo guardar la ficha médica", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la ficha médica: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMascotas_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvMascotas.SelectedRows.Count > 0 && !esNuevo)
                {
                    DataGridViewRow row = dgvMascotas.SelectedRows[0];

                    if (row.Cells["ID_MASCOTA"].Value == null)
                    {
                        groupBox3.Visible = false;
                        btnGuardarFicha.Enabled = false;
                        return;
                    }

                    objMascota.Id = Convert.ToInt32(row.Cells["ID_MASCOTA"].Value);
                    objMascota.IdCliente = Convert.ToInt32(row.Cells["ID_CLIENTE"].Value);
                    objMascota.Nombre = row.Cells["NOMBRE"].Value.ToString();
                    objMascota.Especie = row.Cells["ESPECIE"].Value.ToString();
                    objMascota.Raza = row.Cells["RAZA"].Value?.ToString();
                    objMascota.Sexo = Convert.ToChar(row.Cells["SEXO"].Value?.ToString() ?? " ");
                    objMascota.FechaNacimiento = row.Cells["FECHA_NACIMIENTO"].Value != DBNull.Value ?
                        (DateTime?)Convert.ToDateTime(row.Cells["FECHA_NACIMIENTO"].Value) : null;
                    objMascota.Peso = row.Cells["PESO"].Value != DBNull.Value ?
                        (decimal?)Convert.ToDecimal(row.Cells["PESO"].Value) : null;
                    objMascota.Color = row.Cells["COLOR"].Value?.ToString();

                    txtId.Text = objMascota.Id.ToString();
                    cmbClientes.SelectedValue = objMascota.IdCliente;
                    txtNombre.Text = objMascota.Nombre;
                    txtEspecie.Text = objMascota.Especie;
                    txtRaza.Text = objMascota.Raza;
                    cmbSexo.Text = objMascota.Sexo == 'M' ? "Macho" : "Hembra";
                    dtpFechaNacimiento.Value = objMascota.FechaNacimiento ?? DateTime.Today;
                    txtPeso.Text = objMascota.Peso?.ToString();
                    txtColor.Text = objMascota.Color;

                    // Cargar foto
                    byte[] fotoBytes = objMascota.ObtenerFotoMascota(objMascota.Id);
                    if (fotoBytes != null && fotoBytes.Length > 0)
                    {
                        using (MemoryStream ms = new MemoryStream(fotoBytes))
                        {
                            picFoto.Image = Image.FromStream(ms);
                        }
                        txtFoto.Text = "Foto cargada desde base de datos";
                    }
                    else
                    {
                        picFoto.Image = null;
                        txtFoto.Text = "";
                    }

                    groupBox3.Visible = true;
                    btnGuardarFicha.Enabled = true;
                    CargarFichaMedica(objMascota.Id);
                }
                else
                {
                    groupBox3.Visible = false;
                    btnGuardarFicha.Enabled = false;
                    picFoto.Image = null;
                    txtFoto.Text = "";
                }

                btnGrabar.Enabled = false;
                btnEliminar.Enabled = dgvMascotas.SelectedRows.Count > 0;
                btnActualizar.Enabled = dgvMascotas.SelectedRows.Count > 0;
                btnNuevo.Enabled = true;
                esNuevo = false;
                lblEncabezado.Text = dgvMascotas.SelectedRows.Count > 0 ? "Editar Mascota" : "Gestión de Mascotas";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al seleccionar mascota: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarFichaMedica(int idMascota)
        {
            try
            {
                DataTable ficha = objMascota.ObtenerFichaMedica(idMascota);

                if (ficha != null && ficha.Rows.Count > 0)
                {
                    txtAlergias.Text = ficha.Rows[0]["ALERGIAS"]?.ToString() ?? "";
                    txtEnfermedades.Text = ficha.Rows[0]["ENFERMEDADES_CRONICAS"]?.ToString() ?? "";
                    txtObservaciones.Text = ficha.Rows[0]["OBSERVACIONES"]?.ToString() ?? "";
                }
                else
                {
                    txtAlergias.Text = "";
                    txtEnfermedades.Text = "";
                    txtObservaciones.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la ficha médica: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAlergias.Text = "";
                txtEnfermedades.Text = "";
                txtObservaciones.Text = "";
            }
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedIndex != -1 && cmbClientes.SelectedItem is DataRowView drv)
            {
                txtNombreCliente.Text = drv["NOMBRE"].ToString();
                txtApellidoCliente.Text = drv["APELLIDO"].ToString();

                CargarMascotas();
            }
            else
            {
                txtNombreCliente.Text = "";
                txtApellidoCliente.Text = "";
                dgvMascotas.DataSource = null;
            }
        }


        private void txtPeso_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void RecargarTablaMascotas()
        {
            dgvMascotas.DataSource = objMascota.ObtenerMascotasPorCliente(0);
        }

        private void btnRecargarTabla_Click(object sender, EventArgs e)
        {
            RecargarTablaMascotas();
        }

        private void picFoto_Click(object sender, EventArgs e)
        {

        }
    }
}