using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmDetalleFactura : Form
    {
        private CL_Factura objFactura = new CL_Factura();
        private int idFactura;

        public frmDetalleFactura(int idFactura)
        {
            InitializeComponent();
            this.idFactura = idFactura;
            Text = $"Detalle de Factura #{idFactura}";
            ConfigurarDataGridViews();
        }

        private void frmDetalleFactura_Load(object sender, EventArgs e)
        {
            CargarDetalleFactura();
        }
        private void ConfigurarDataGridViews()
        {
            // Configurar dgvServicios
            dgvServicios.Columns.Clear();
            dgvServicios.Columns.Add("Nombre", "Nombre Servicio");
            dgvServicios.Columns.Add("Descripcion", "Descripción");
            dgvServicios.Columns.Add("Precio", "Precio Unitario");
            dgvServicios.Columns.Add("Total", "Total Servicio");
            dgvServicios.Columns.Add("Veterinario", "Veterinario");
            dgvServicios.Columns.Add("Especialidad", "Especialidad");
            dgvServicios.Columns.Add("ID_Atencion", "ID Atención Médica");
            dgvServicios.Columns.Add("ID_Mascota", "ID Mascota");

            // Configurar dgvMascotas
            dgvMascotas.Columns.Clear();
            dgvMascotas.Columns.Add("Nombre", "Nombre Mascota");
            dgvMascotas.Columns.Add("Especie", "Especie");
            dgvMascotas.Columns.Add("Raza", "Raza");
            dgvMascotas.Columns.Add("Sexo", "Sexo");
            dgvMascotas.Columns.Add("Nacimiento", "Fecha Nacimiento");
            dgvMascotas.Columns.Add("Peso", "Peso");
            dgvMascotas.Columns.Add("Color", "Color");
            dgvMascotas.Columns.Add("Diagnostico", "Diagnóstico");
            dgvMascotas.Columns.Add("Tratamiento", "Tratamiento");
            dgvMascotas.Columns.Add("Observaciones", "Observaciones");
            dgvMascotas.Columns.Add("FechaAtencion", "Fecha Atención");

            // Configurar dgvMedicamentos
            dgvMedicamentos.Columns.Clear();
            dgvMedicamentos.Columns.Add("Nombre", "Medicamento");
            dgvMedicamentos.Columns.Add("Descripcion", "Descripción");
            dgvMedicamentos.Columns.Add("Precio", "Precio");
            dgvMedicamentos.Columns.Add("Dosis", "Dosis");
            dgvMedicamentos.Columns.Add("Frecuencia", "Frecuencia");
            dgvMedicamentos.Columns.Add("Duracion", "Duración");

            // Configurar dgvInstrumentos
            dgvInstrumentos.Columns.Clear();
            dgvInstrumentos.Columns.Add("Nombre", "Instrumento");
            dgvInstrumentos.Columns.Add("Descripcion", "Descripción");
            dgvInstrumentos.Columns.Add("Costo", "Costo Uso");
            dgvVacunas.Columns.Clear();
            dgvVacunas.Columns.Add("IDMascota", "ID Mascota");
            dgvVacunas.Columns.Add("NombreMascota", "Nombre Mascota");
            dgvVacunas.Columns.Add("IDVacuna", "ID Vacuna");
            dgvVacunas.Columns.Add("NombreVacuna", "Nombre Vacuna");
            dgvVacunas.Columns.Add("Descripcion", "Descripción");
            dgvVacunas.Columns.Add("FechaAplicacion", "Fecha Aplicación");
            dgvVacunas.Columns.Add("FechaProxima", "Fecha Próxima");
        }
        private void CargarDetalleFactura()
        {
            try
            {
                // Obtener todos los DataTables del procedimiento almacenado
                DataSet dsDetalle = objFactura.ObtenerDetalleFactura(idFactura);

                if (dsDetalle.Tables.Count == 0 || dsDetalle.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("No se encontró el detalle de la factura.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Mostrar datos del cliente (primer DataTable)
                MostrarDatosCliente(dsDetalle.Tables[0]);

                // Mostrar datos de factura (segundo DataTable)
                if (dsDetalle.Tables.Count > 1)
                {
                    MostrarDatosFactura(dsDetalle.Tables[1]);
                }

                // Mostrar servicios (tercer DataTable) - solo los de esta factura
                if (dsDetalle.Tables.Count > 2)
                {
                    MostrarServicios(dsDetalle.Tables[2]);
                }

                // Mostrar mascotas (cuarto DataTable) - solo las de esta factura
                if (dsDetalle.Tables.Count > 3)
                {
                    MostrarMascotas(dsDetalle.Tables[3]);
                }

                // Mostrar medicamentos (quinto DataTable) - solo los de esta factura
                if (dsDetalle.Tables.Count > 4)
                {
                    MostrarMedicamentos(dsDetalle.Tables[4]);
                }

                // Mostrar instrumentos (sexto DataTable) - solo los de esta factura
                if (dsDetalle.Tables.Count > 5)
                {
                    MostrarInstrumentos(dsDetalle.Tables[5]);
                }
                if (dsDetalle.Tables.Count > 6)
                {
                    MostrarVacunas(dsDetalle.Tables[6]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar detalle de factura: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarDatosCliente(DataTable dtDetalle)
        {
            txtCliente.Text = dtDetalle.Rows[0]["NOMBRE_CLIENTE"].ToString();
            txtCedula.Text = dtDetalle.Rows[0]["CEDULA"].ToString();
            txtTelefono.Text = dtDetalle.Rows[0]["TELEFONO"].ToString();
            txtDireccion.Text = dtDetalle.Rows[0]["DIRECCION"].ToString();
            txtEmail.Text = dtDetalle.Rows[0]["CORREO_ELECTRONICO"].ToString();
        }

        private void MostrarDatosFactura(DataTable dtDetalle)
        {
            if (dtDetalle.Columns.Contains("ID_FACTURA"))
            {
                txtNumeroFactura.Text = dtDetalle.Rows[0]["ID_FACTURA"].ToString();
            }
            else
            {
                txtNumeroFactura.Text = idFactura.ToString();
            }
            if (dtDetalle.Rows.Count > 0 && dtDetalle.Columns.Contains("FECHA"))
            {
                txtNumeroFactura.Text = dtDetalle.Rows[0]["ID_FACTURA"].ToString();
                txtFecha.Text = Convert.ToDateTime(dtDetalle.Rows[0]["FECHA"]).ToString("dd/MM/yyyy HH:mm");
                txtSubtotal.Text = Convert.ToDecimal(dtDetalle.Rows[0]["SUBTOTAL"]).ToString("C2");
                txtIVA.Text = Convert.ToDecimal(dtDetalle.Rows[0]["IVA"]).ToString("C2");
                txtTotal.Text = Convert.ToDecimal(dtDetalle.Rows[0]["TOTAL"]).ToString("C2");
                txtEstado.Text = dtDetalle.Rows[0]["ESTADO"].ToString();
                txtMetodoPago.Text = dtDetalle.Rows[0]["METODO"].ToString();
            }
            else
            {
                MessageBox.Show("No se encontraron los datos de la factura.", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarServicios(DataTable dtDetalle)
        {
            dgvServicios.Rows.Clear();

            foreach (DataRow row in dtDetalle.Rows)
            {
                dgvServicios.Rows.Add(
                    row["NOMBRE_SERVICIO"].ToString(),
                    row["DESCRIPCION_SERVICIO"].ToString(),
                    Convert.ToDecimal(row["PRECIO_UNITARIO"]).ToString("C2"),
                    Convert.ToDecimal(row["TOTAL_SERVICIO"]).ToString("C2"),
                    row["VETERINARIO"].ToString(),
                    row["ESPECIALIDAD"].ToString(),
                    row["ID_ATENCION_MEDICA"].ToString(),
                    row["ID_MASCOTA"].ToString()
                );
            }
        }


        private void MostrarMascotas(DataTable dtDetalle)
        {
            dgvMascotas.Rows.Clear();

            foreach (DataRow row in dtDetalle.Rows)
            {
                if (row["NOMBRE_MASCOTA"] != DBNull.Value)
                {
                    dgvMascotas.Rows.Add(
                        row["NOMBRE_MASCOTA"].ToString(),
                        row["ESPECIE"].ToString(),
                        row["RAZA"].ToString(),
                        row["SEXO"]?.ToString() == "M" ? "Macho" : "Hembra",
                        Convert.ToDateTime(row["FECHA_NACIMIENTO"]).ToString("dd/MM/yyyy"),
                        row["PESO"].ToString(),
                        row["COLOR"].ToString(),
                        row["DIAGNOSTICO"].ToString(),
                        row["TRATAMIENTO"].ToString(),
                        row["OBSERVACIONES_ATENCION"].ToString(),
                        Convert.ToDateTime(row["FECHA_ATENCION"]).ToString("dd/MM/yyyy HH:mm")
                    );
                }
            }
        }

        private void MostrarMedicamentos(DataTable dtDetalle)
        {
            dgvMedicamentos.Rows.Clear();

            foreach (DataRow row in dtDetalle.Rows)
            {
                if (row["MEDICAMENTO"] != DBNull.Value)
                {
                    dgvMedicamentos.Rows.Add(
                        row["MEDICAMENTO"].ToString(),
                        row["DESCRIPCION"].ToString(),
                        Convert.ToDecimal(row["PRECIO"]).ToString("C2"),
                        row["DOSIS"].ToString(),
                        row["FRECUENCIA"].ToString(),
                        row["DURACION"].ToString()
                    );
                }
            }
        }

        private void MostrarInstrumentos(DataTable dtDetalle)
        {
            dgvInstrumentos.Rows.Clear();

            foreach (DataRow row in dtDetalle.Rows)
            {
                if (row["INSTRUMENTO"] != DBNull.Value)
                {
                    dgvInstrumentos.Rows.Add(
                        row["INSTRUMENTO"].ToString(),
                        row["DESCRIPCION"].ToString(),
                        Convert.ToDecimal(row["COSTO_USO"]).ToString("C2")
                    );
                }
            }
        }
        private void MostrarVacunas(DataTable dtDetalle)
        {
            dgvVacunas.Rows.Clear();

            foreach (DataRow row in dtDetalle.Rows)
            {
                dgvVacunas.Rows.Add(
                    row["ID_MASCOTA"].ToString(),
                    row["NOMBRE_MASCOTA"].ToString(),
                    row["ID_VACUNA"].ToString(),
                    row["NOMBRE_VACUNA"].ToString(),
                    row["DESCRIPCION"].ToString(),
                    Convert.ToDateTime(row["FECHA_APLICACION"]).ToString("dd/MM/yyyy"),
                    Convert.ToDateTime(row["FECHA_PROXIMA"]).ToString("dd/MM/yyyy")
                );
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtMetodoPago_TextChanged(object sender, EventArgs e)
        {

        }
    }
}