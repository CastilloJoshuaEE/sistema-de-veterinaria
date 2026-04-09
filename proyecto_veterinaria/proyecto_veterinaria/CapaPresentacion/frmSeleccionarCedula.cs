using CapaDatos.Interface;
using System;
using System.Data;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class frmSeleccionarCedula : Form
    {
        public string CedulaSeleccionada { get; private set; }
        private CL_InterfaceCliente obj_cliente = new CL_InterfaceCliente();

        public frmSeleccionarCedula()
        {
            InitializeComponent();
            CargarCedulasClientes();
        }

        private void CargarCedulasClientes()
        {
            try
            {
                var dtCedulas = obj_cliente.ObtenerCedulasClientes();
                if (dtCedulas.Rows.Count > 0)
                {
                    cmbCedulasCliente.DataSource = dtCedulas;
                    cmbCedulasCliente.DisplayMember = "CEDULA";
                    cmbCedulasCliente.ValueMember = "CEDULA";
                }
                else
                {
                    MessageBox.Show("No hay clientes registrados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar cédulas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbCedulasCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCedulasCliente.SelectedValue != null)
            {
                string cedula = cmbCedulasCliente.SelectedValue.ToString();
                var cliente = obj_cliente.ObtenerClientePorCedula(cedula);

                if (cliente != null && cliente.Rows.Count > 0)
                {
                    txtNombreCliente.Text = cliente.Rows[0]["NOMBRE"].ToString();
                    txtTelefonoCliente.Text = cliente.Rows[0]["TELEFONO"].ToString();
                    txtEmailCliente.Text = cliente.Rows[0]["CORREO_ELECTRONICO"].ToString();
                }
                else
                {
                    LimpiarCamposCliente();
                }
            }
        }

        private void LimpiarCamposCliente()
        {
            txtNombreCliente.Clear();
            txtTelefonoCliente.Clear();
            txtEmailCliente.Clear();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (cmbCedulasCliente.SelectedValue != null)
            {
                CedulaSeleccionada = cmbCedulasCliente.SelectedValue.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Debe seleccionar una cédula válida", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}