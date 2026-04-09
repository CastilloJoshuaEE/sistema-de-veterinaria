using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmMetodoPago : Form
    {
        public string MetodoPago { get; private set; }
        public string CuentaOrigen { get; private set; }
        public string CuentaDestino { get; private set; }
        public decimal TotalPagar { get; private set; }

        private decimal totalAPagar;

        public frmMetodoPago(decimal totalAPagar)
        {
            InitializeComponent();
            this.totalAPagar = totalAPagar;
            this.TotalPagar = totalAPagar;
            this.CuentaDestino = "0123456789"; 
        }

        private void frmMetodoPago_Load(object sender, EventArgs e)
        {
            CargarMetodosPago();
            ConfigurarControles();
            MostrarTotal();
        }

        private void CargarMetodosPago()
        {
            cmbMetodoPago.Items.AddRange(new object[] { "EFECTIVO", "TRANSFERENCIA BANCARIA" });
            cmbMetodoPago.SelectedIndex = 0;
        }

        private void ConfigurarControles()
        {
            // Configurar TextBox para el total
            txtTotal.Text = totalAPagar.ToString("C2");
            txtTotal.ReadOnly = true;

            // Configurar TextBox para cuenta destino
            txtCuentaDestino.Text = "0123456789";
            txtCuentaDestino.ReadOnly = true;

            // Inicialmente deshabilitar campos de transferencia
            HabilitarCamposTransferencia(false);
        }

        private void MostrarTotal()
        {
            lblTotal.Text = $"Total a Pagar: {totalAPagar.ToString("C2")}";
        }

        private void cmbMetodoPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esTransferencia = cmbMetodoPago.SelectedItem.ToString() == "TRANSFERENCIA BANCARIA";
            HabilitarCamposTransferencia(esTransferencia);
        }

        private void HabilitarCamposTransferencia(bool habilitar)
        {
            lblCuentaOrigen.Enabled = habilitar;
            txtCuentaOrigen.Enabled = habilitar;
            lblCuentaDestino.Enabled = habilitar;
            txtCuentaDestino.Enabled = habilitar;

            if (!habilitar)
            {
                txtCuentaOrigen.Clear();
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarDatos())
            {
                MetodoPago = cmbMetodoPago.SelectedItem.ToString();
                CuentaOrigen = txtCuentaOrigen.Text.Trim();
                CuentaDestino = txtCuentaDestino.Text.Trim();
                TotalPagar = totalAPagar;

                if (MetodoPago == "EFECTIVO")
                {
                    CuentaOrigen = null;
                    CuentaDestino = null;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.Tag != null && this.Tag is int idAtencionMedica)
                {
                    var atencionMedica = new CL_AtencionMedica();
                    bool eliminado = atencionMedica.EliminarAtencionMedica(idAtencionMedica);

                    if (!eliminado)
                    {
                        MessageBox.Show("Operación cancelada. No se registró la atención médica.",
                           "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                DialogResult = DialogResult.Cancel;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cancelar la atención: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarDatos()
        {
            if (cmbMetodoPago.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un método de pago", "Validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMetodoPago.Focus();
                return false;
            }

            if (cmbMetodoPago.SelectedItem.ToString() == "TRANSFERENCIA BANCARIA" &&
                string.IsNullOrWhiteSpace(txtCuentaOrigen.Text))
            {
                MessageBox.Show("Ingrese el número de cuenta de origen", "Validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCuentaOrigen.Focus();
                return false;
            }

            return true;
        }
    }
}