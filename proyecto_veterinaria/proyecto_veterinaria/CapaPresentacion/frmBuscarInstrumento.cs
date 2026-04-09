using CapaNegocio;
using System;
using System.Data;
using System.Windows.Forms;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmBuscarInstrumento : Form
    {
        public CL_Instrumento InstrumentoSeleccionado { get; private set; }
        private DataTable instrumentosDisponibles;

        public frmBuscarInstrumento()
        {
            InitializeComponent();
            InstrumentoSeleccionado = new CL_Instrumento();
        }

        private void frmBuscarInstrumento_Load(object sender, EventArgs e)
        {
            CargarInstrumentos();
        }

        private void CargarInstrumentos()
        {
            try
            {
                CL_Instrumento objInstrumento = new CL_Instrumento();
                instrumentosDisponibles = objInstrumento.ObtenerInstrumentosDisponibles();

                dgvInstrumentos.DataSource = instrumentosDisponibles;
                dgvInstrumentos.Columns["ID_INSTRUMENTO"].Visible = false;
                dgvInstrumentos.Columns["COSTO_USO"].DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar instrumentos: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvInstrumentos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Solo seleccionar, no agregar todavía
                int idInstrumento = Convert.ToInt32(dgvInstrumentos.Rows[e.RowIndex].Cells["ID_INSTRUMENTO"].Value);
                var instrumento = new CL_Instrumento().ObtenerInstrumentoPorId(idInstrumento);
            }
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            if (dgvInstrumentos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un instrumento primero", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idInstrumento = Convert.ToInt32(dgvInstrumentos.SelectedRows[0].Cells["ID_INSTRUMENTO"].Value);
            InstrumentoSeleccionado = new CL_Instrumento().ObtenerInstrumentoPorId(idInstrumento);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtDosis_TextChanged(object sender, EventArgs e)
        {

        }
    }
}