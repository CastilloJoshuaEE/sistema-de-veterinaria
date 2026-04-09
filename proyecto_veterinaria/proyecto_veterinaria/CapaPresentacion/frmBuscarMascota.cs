using System;
using System.Data;
using System.Windows.Forms;
using CapaNegocio;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmBuscarMascota : Form
    {
        private CL_Mascota objMascota = new CL_Mascota();
        public CL_Mascota MascotaSeleccionada { get; private set; }

        public frmBuscarMascota()
        {
            InitializeComponent();
            CargarMascotas();
        }

        private void CargarMascotas()
        {
            DataTable dt = objMascota.ObtenerMascotasPorCliente(0); // Puedes adaptar este filtro
            dgvMascotas.DataSource = dt;
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            if (dgvMascotas.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dgvMascotas.SelectedRows[0];
                MascotaSeleccionada = new CL_Mascota
                {
                    Id = Convert.ToInt32(fila.Cells["ID_MASCOTA"].Value),
                    IdCliente = Convert.ToInt32(fila.Cells["ID_CLIENTE"].Value),
                    Nombre = fila.Cells["NOMBRE"].Value.ToString(),
                    Especie = fila.Cells["ESPECIE"].Value.ToString(),
                    Raza = fila.Cells["RAZA"].Value.ToString(),
                    Sexo = fila.Cells["SEXO"].Value.ToString()[0],
                    FechaNacimiento = Convert.ToDateTime(fila.Cells["FECHA_NACIMIENTO"].Value)
                };

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Seleccione una mascota de la lista.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
