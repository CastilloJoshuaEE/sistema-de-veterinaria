using CapaNegocio;
using CapaPresentacion;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmServicio : Form
    {
        private CL_Servicio obj_servicio = new CL_Servicio();
        private bool isDarkMode = false;
        private bool modoEdicion = false;

        public frmServicio(bool darkMode = false)
        {
            InitializeComponent();
            isDarkMode = darkMode;
            AplicarTema(isDarkMode);
            ConfigurarControles();
            ConfigurarDataGridViews();
        }

        private void frmServicio_Load(object sender, EventArgs e)
        {
            CargarServicios();
            LimpiarControles();
        }

        private void ConfigurarControles()
        {
            btnNuevo.Enabled = true;
            btnGrabar.Enabled = false;
            btnCancelar.Enabled = false;
            btnEliminar.Enabled = false;
            gbAsignacionVeterinarios.Enabled = false;
        }

        private void ConfigurarDataGridViews()
        {
            // Configurar dgvServicios
            dgvServicios.AutoGenerateColumns = false;
            dgvServicios.Columns.Add("ID_SERVICIO", "ID");
            dgvServicios.Columns.Add("NOMBRE_SERVICIO", "Nombre");
            dgvServicios.Columns.Add("PRECIO", "Precio");
            dgvServicios.Columns.Add("DURACION_ESTIMADA", "Duración (min)");
            dgvServicios.Columns.Add("ESTADO", "Estado");

            // Configurar dgvVeterinariosAsignados
            dgvVeterinariosAsignados.AutoGenerateColumns = false;
            dgvVeterinariosAsignados.Columns.Add("ID_SERVICIO_VETERINARIO", "ID Asignación");
            dgvVeterinariosAsignados.Columns.Add("NOMBRE_COMPLETO", "Veterinario");
            dgvVeterinariosAsignados.Columns.Add("ESPECIALIDAD", "Especialidad");
            dgvVeterinariosAsignados.Columns.Add("FECHA_ASIGNACION", "Fecha Asignación");

            // Configurar dgvVeterinariosDisponibles
            dgvVeterinariosDisponibles.AutoGenerateColumns = false;
            dgvVeterinariosDisponibles.Columns.Add("ID_VETERINARIO", "ID");
            dgvVeterinariosDisponibles.Columns.Add("NOMBRE_COMPLETO", "Veterinario");
            dgvVeterinariosDisponibles.Columns.Add("ESPECIALIDAD", "Especialidad");
        }

        private void CargarServicios()
        {
            dgvServicios.Rows.Clear();
            var dtServicios = obj_servicio.ObtenerServicios();

            foreach (DataRow row in dtServicios.Rows)
            {
                dgvServicios.Rows.Add(
                    row["ID_SERVICIO"],
                    row["NOMBRE_SERVICIO"],
                    row["PRECIO"],
                    row["DURACION_ESTIMADA"],
                    Convert.ToBoolean(row["ESTADO"]) ? "Activo" : "Inactivo"
                );
            }
        }

        private void LimpiarControles()
        {
            txtIdServicio.Text = "";
            txtNombreServicio.Text = "";
            txtDescripcion.Text = "";
            txtPrecio.Text = "";
            txtDuracion.Text = "";
            chkEstado.Checked = true;
            modoEdicion = false;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarControles();
            btnNuevo.Enabled = false;
            btnGrabar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = false;
            gbAsignacionVeterinarios.Enabled = false;
            txtNombreServicio.Focus();
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatosServicio())
                return;

            obj_servicio.Nombre = txtNombreServicio.Text.Trim();
            obj_servicio.Descripcion = txtDescripcion.Text.Trim();
            obj_servicio.Precio = decimal.Parse(txtPrecio.Text);
            obj_servicio.Duracion = int.Parse(txtDuracion.Text);
            obj_servicio.Estado = chkEstado.Checked;

            bool resultado;
            if (modoEdicion)
            {
                obj_servicio.IdServicio = Convert.ToInt32(txtIdServicio.Text);
                resultado = obj_servicio.ActualizarServicio();
                if (resultado)
                    MessageBox.Show("Servicio actualizado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                resultado = obj_servicio.RegistrarServicio();
                if (resultado)
                    MessageBox.Show("Servicio registrado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (resultado)
            {
                CargarServicios();
                ConfigurarControles();
                LimpiarControles();
            }
            else
            {
                MessageBox.Show("Error al guardar el servicio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LimpiarControles();
        }

        private bool ValidarDatosServicio()
        {
            if (string.IsNullOrWhiteSpace(txtNombreServicio.Text))
            {
                MessageBox.Show("El nombre del servicio es obligatorio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("El precio debe ser un valor numérico positivo", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtDuracion.Text, out int duracion) || duracion <= 0)
            {
                MessageBox.Show("La duración debe ser un número entero positivo", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarControles();
            ConfigurarControles();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvServicios.SelectedRows.Count == 0)
                return;

            int idServicio = Convert.ToInt32(dgvServicios.SelectedRows[0].Cells["ID_SERVICIO"].Value);

            DialogResult confirm = MessageBox.Show(
                "¿Está seguro de eliminar este servicio? Se eliminarán también todas sus asignaciones a veterinarios.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                obj_servicio.IdServicio = idServicio;
                bool resultado = obj_servicio.EliminarServicio();
                if (resultado)
                {
                    MessageBox.Show("Servicio eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarServicios();
                    ConfigurarControles();
                    LimpiarControles();
                }
                else
                {
                    MessageBox.Show("No se puede eliminar el servicio porque su información está presente en los archivos históricos de la aplicación veterinaria. Es importante que su registro se mantenga para conservar la integridad de los datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvServicios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvServicios.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvServicios.SelectedRows[0];
                txtIdServicio.Text = row.Cells["ID_SERVICIO"].Value.ToString();
                txtNombreServicio.Text = row.Cells["NOMBRE_SERVICIO"].Value.ToString();

                // Obtener detalles completos del servicio
                int idServicio = Convert.ToInt32(row.Cells["ID_SERVICIO"].Value);
                var dtServicio = obj_servicio.ObtenerServicioPorId(idServicio);

                if (dtServicio.Rows.Count > 0)
                {
                    DataRow servicio = dtServicio.Rows[0];
                    txtDescripcion.Text = servicio["DESCRIPCION"].ToString();
                    txtPrecio.Text = servicio["PRECIO"].ToString();
                    txtDuracion.Text = servicio["DURACION_ESTIMADA"].ToString();
                    chkEstado.Checked = Convert.ToBoolean(servicio["ESTADO"]);
                }

                // Cargar veterinarios asignados
                CargarVeterinariosAsignados(idServicio);
                // Cargar veterinarios disponibles
                CargarVeterinariosDisponibles(idServicio);

                btnNuevo.Enabled = true;
                btnGrabar.Enabled = true;
                btnCancelar.Enabled = true;
                btnEliminar.Enabled = true;
                gbAsignacionVeterinarios.Enabled = true;
                modoEdicion = true;
            }
        }

        private void CargarVeterinariosAsignados(int idServicio)
        {
            dgvVeterinariosAsignados.Rows.Clear();
            var dtVeterinarios = obj_servicio.ObtenerVeterinariosAsignados(idServicio);

            foreach (DataRow row in dtVeterinarios.Rows)
            {
                dgvVeterinariosAsignados.Rows.Add(
                    row["ID_SERVICIO_VETERINARIO"],
                    $"{row["NOMBRE"]} {row["APELLIDO"]}",
                    row["ESPECIALIDAD"],
                    Convert.ToDateTime(row["FECHA_ASIGNACION"]).ToShortDateString()
                );
            }
        }

        private void CargarVeterinariosDisponibles(int idServicio)
        {
            dgvVeterinariosDisponibles.Rows.Clear();
            var dtVeterinarios = obj_servicio.ObtenerVeterinariosNoAsignados(idServicio);

            foreach (DataRow row in dtVeterinarios.Rows)
            {
                dgvVeterinariosDisponibles.Rows.Add(
                    row["ID_VETERINARIO"],
                    $"{row["NOMBRE"]} {row["APELLIDO"]}",
                    row["ESPECIALIDAD"]
                );
            }
        }

        private void btnAsignarVeterinarios_Click(object sender, EventArgs e)
        {
            if (dgvServicios.SelectedRows.Count == 0 || dgvVeterinariosDisponibles.SelectedRows.Count == 0)
                return;

            int idServicio = Convert.ToInt32(txtIdServicio.Text);
            string idsVeterinarios = string.Join(",",
                dgvVeterinariosDisponibles.SelectedRows
                    .Cast<DataGridViewRow>()
                    .Select(r => r.Cells["ID_VETERINARIO"].Value.ToString()));

            bool resultado = obj_servicio.AsignarMultiplesVeterinarios(idServicio, idsVeterinarios);

            if (resultado)
            {
                MessageBox.Show("Veterinarios asignados correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarVeterinariosAsignados(idServicio);
                CargarVeterinariosDisponibles(idServicio);
            }
            else
            {
                MessageBox.Show("Error al asignar veterinarios", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuitarVeterinario_Click(object sender, EventArgs e)
        {
            if (dgvVeterinariosAsignados.SelectedRows.Count == 0)
                return;

            int idAsignacion = Convert.ToInt32(dgvVeterinariosAsignados.SelectedRows[0].Cells["ID_SERVICIO_VETERINARIO"].Value);

            DialogResult confirm = MessageBox.Show(
                "¿Está seguro de quitar este veterinario del servicio?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                bool resultado = obj_servicio.EliminarAsignacionVeterinario(idAsignacion);

                if (resultado)
                {
                    int idServicio = Convert.ToInt32(txtIdServicio.Text);
                    MessageBox.Show("Veterinario quitado del servicio", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarVeterinariosAsignados(idServicio);
                    CargarVeterinariosDisponibles(idServicio);
                }
                else
                {
                    MessageBox.Show("Error al quitar veterinario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // Solo permitir un punto decimal
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtDuracion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void btnRegistrarVeterinario_Click(object sender, EventArgs e)
        {
            frmVeterinario ventanaVeterinario = new frmVeterinario();
            ventanaVeterinario.ShowDialog();
        }

        private void chkEstado_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }
    }
}