using CapaNegocio;
using System;
using System.Data;
using System.Windows.Forms;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmBuscarMedicamento : Form
    {
        public CL_Medicamento MedicamentoSeleccionado { get; private set; }
        private DataTable medicamentosDisponibles;

        public frmBuscarMedicamento()
        {
            InitializeComponent();
            MedicamentoSeleccionado = new CL_Medicamento();

            txtDosis.KeyPress += SoloNumeros_KeyPress;
            txtFrecuencia.KeyPress += SoloNumeros_KeyPress;
            txtDuracion.KeyPress += SoloNumeros_KeyPress;
        }


        private void frmBuscarMedicamento_Load(object sender, EventArgs e)
        {
            CargarMedicamentos();
        }

        private void CargarMedicamentos()
        {
            try
            {
                CL_Medicamento objMedicamento = new CL_Medicamento();
                medicamentosDisponibles = objMedicamento.ObtenerMedicamentosDisponibles();

                dgvMedicamentos.DataSource = medicamentosDisponibles;
                dgvMedicamentos.Columns["ID_MEDICAMENTO"].Visible = false;
                dgvMedicamentos.Columns["PRECIO"].DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar medicamentos: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMedicamentos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Solo seleccionar, no agregar todavía
                int idMedicamento = Convert.ToInt32(dgvMedicamentos.Rows[e.RowIndex].Cells["ID_MEDICAMENTO"].Value);
                var medicamento = new CL_Medicamento().ObtenerMedicamentoPorId(idMedicamento);

                txtNombre.Text = medicamento.Nombre;
                txtDescripcion.Text = medicamento.Descripcion;
                txtPrecio.Text = medicamento.Precio.ToString("C2");
            }
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            if (dgvMedicamentos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un medicamento primero", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de campos numéricos > 0
            if (!ValidarCamposNumericos())
            {
                return;
            }

            int idMedicamento = Convert.ToInt32(dgvMedicamentos.SelectedRows[0].Cells["ID_MEDICAMENTO"].Value);

            MedicamentoSeleccionado = new CL_Medicamento().ObtenerMedicamentoPorId(idMedicamento);
            MedicamentoSeleccionado.Dosis = txtDosis.Text;
            MedicamentoSeleccionado.Frecuencia = txtFrecuencia.Text;
            MedicamentoSeleccionado.Duracion = txtDuracion.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private bool ValidarCamposNumericos()
        {
            if (!EsNumeroPositivo(txtDosis.Text))
            {
                MessageBox.Show("La dosis debe ser un número mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDosis.Focus();
                return false;
            }

            if (!EsNumeroPositivo(txtFrecuencia.Text))
            {
                MessageBox.Show("La frecuencia debe ser un número mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFrecuencia.Focus();
                return false;
            }

            if (!EsNumeroPositivo(txtDuracion.Text))
            {
                MessageBox.Show("La duración debe ser un número mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDuracion.Focus();
                return false;
            }

            return true;
        }

        private bool EsNumeroPositivo(string texto)
        {
            return int.TryParse(texto, out int valor) && valor > 0;
        }
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}