using CapaNegocio;
using System;
using System.Windows.Forms;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmEditarFichaMedica : Form
    {
        private CL_FichaMedica objFichaMedica = new CL_FichaMedica();
        private int idMascota;

        public frmEditarFichaMedica(int idMascota)
        {
            InitializeComponent();
            this.idMascota = idMascota;
            CargarDatosFichaMedica();
        }

        private void CargarDatosFichaMedica()
        {
            var dtFicha = objFichaMedica.ObtenerFichaMedica(idMascota);

            if (dtFicha.Rows.Count > 0)
            {
                txtAlergias.Text = dtFicha.Rows[0]["ALERGIAS"].ToString();
                txtEnfermedadesCronicas.Text = dtFicha.Rows[0]["ENFERMEDADES_CRONICAS"].ToString();
                txtObservaciones.Text = dtFicha.Rows[0]["OBSERVACIONES"].ToString();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                bool resultado = objFichaMedica.ActualizarFichaMedica(
                    idMascota,
                    txtAlergias.Text,
                    txtEnfermedadesCronicas.Text,
                    txtObservaciones.Text
                );

                if (resultado)
                {
                    MessageBox.Show("Ficha médica actualizada correctamente.", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar la ficha médica.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar la ficha médica: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}