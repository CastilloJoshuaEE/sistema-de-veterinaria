using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmFactura : Form
    {
        private CL_Factura objFactura = new CL_Factura();
        private string cedulaCliente;

        public frmFactura(string cedulaCliente)
        {
            InitializeComponent();
            this.cedulaCliente = cedulaCliente;
            lblTitulo.Text = $"Facturas del Cliente: {cedulaCliente}";

            // Configuración para MDI
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        private void frmFactura_Load(object sender, EventArgs e)
        {
            CargarFacturas();
        }

        private void CargarFacturas()
        {
            try
            {
                DataTable dtFacturas = objFactura.ObtenerFacturasPorCedula(cedulaCliente);

                if (dtFacturas.Rows.Count == 0)
                {
                    MessageBox.Show("El cliente no tiene facturas registradas.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnDetalleFactura.Enabled = false;
                    return;
                }

                dgvFacturas.DataSource = dtFacturas;
                ConfigurarColumnasDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar facturas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasDataGrid()
        {
            dgvFacturas.AutoGenerateColumns = false;
            dgvFacturas.Columns.Clear();

            // Configurar columnas según el procedimiento SP_OBTENER_FACTURAS_POR_CEDULA
            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_FACTURA",
                DataPropertyName = "ID_FACTURA",
                HeaderText = "N° Factura",
                Width = 80
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "FECHA",
                DataPropertyName = "FECHA",
                HeaderText = "Fecha",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "dd/MM/yyyy HH:mm",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "SUBTOTAL",
                DataPropertyName = "SUBTOTAL",
                HeaderText = "Subtotal",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "C2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "IVA",
                DataPropertyName = "IVA",
                HeaderText = "IVA",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "C2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "TOTAL",
                DataPropertyName = "TOTAL",
                HeaderText = "Total",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "C2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ESTADO",
                DataPropertyName = "ESTADO",
                HeaderText = "Estado",
                Width = 80
            });

            dgvFacturas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "METODO",
                DataPropertyName = "METODO",
                HeaderText = "Método Pago",
                Width = 100
            });
        }

        private void btnDetalleFactura_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count > 0)
            {
                int idFactura = Convert.ToInt32(dgvFacturas.SelectedRows[0].Cells["ID_FACTURA"].Value);
                frmDetalleFactura detalle = new frmDetalleFactura(idFactura);
                detalle.ShowDialog();
            }
            else
            {
                MessageBox.Show("Seleccione una factura para ver su detalle.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvFacturas_SelectionChanged(object sender, EventArgs e)
        {
            btnDetalleFactura.Enabled = dgvFacturas.SelectedRows.Count > 0;
        }
    }
}