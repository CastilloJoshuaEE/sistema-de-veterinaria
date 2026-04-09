using CapaDatos.Interface;
using CapaNegocio;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmHistorialMedico : Form
    {
        private CL_Mascota objMascota = new CL_Mascota();
        private CL_Cliente objCliente = new CL_Cliente();
        private CL_Historial objHistorial = new CL_Historial();
        private CL_FichaMedica objFichaMedica = new CL_FichaMedica();

        private int idMascotaSeleccionada = 0;
        private int idClienteSeleccionado = 0;

        public frmHistorialMedico()
        {
            InitializeComponent();
            ConfigurarControles();
        }

        private void ConfigurarControles()
        {
            // Configurar DataGridViews
            ConfigurarDataGridViewHistorial();
            ConfigurarDataGridViewFichaMedica();
            ConfigurarDataGridViewVacunas();
            // Configurar eventos
            btnBuscarMascota.Click += BtnBuscarMascota_Click;
            btnActualizarFicha.Click += BtnActualizarFicha_Click;
           
        }
        private void ConfigurarDataGridViewVacunas()
        {
            dgvVacunas.Columns.Clear();

            dgvVacunas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "NOMBRE",
                HeaderText = "Vacuna",
                DataPropertyName = "NOMBRE",
                Width = 150
            });

            dgvVacunas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "DESCRIPCION",
                HeaderText = "Descripción",
                DataPropertyName = "DESCRIPCION",
                Width = 200
            });

            dgvVacunas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "FECHA_APLICACION",
                HeaderText = "Fecha Aplicación",
                DataPropertyName = "FECHA_APLICACION",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dgvVacunas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "FECHA_PROXIMA",
                HeaderText = "Próxima Aplicación",
                DataPropertyName = "FECHA_PROXIMA",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

        }
        private void ConfigurarDataGridViewHistorial()
        {
            dgvHistorial.AutoGenerateColumns = false;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvHistorial.Columns.Clear();

            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn()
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

            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "NOMBRE_SERVICIO",
                DataPropertyName = "NOMBRE_SERVICIO",
                HeaderText = "Servicio",
                Width = 150
            });

            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "VETERINARIO",
                DataPropertyName = "VETERINARIO",
                HeaderText = "Veterinario",
                Width = 150
            });

            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "INSTRUMENTOS_USADOS",
                DataPropertyName = "INSTRUMENTOS_USADOS",
                HeaderText = "Instrumentos Usados",
                Width = 200
            });

            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "MEDICAMENTOS_RECETADOS",
                DataPropertyName = "MEDICAMENTOS_RECETADOS",
                HeaderText = "Medicamentos Recetados",
                Width = 250
            });

            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "DIAGNOSTICO",
                DataPropertyName = "DIAGNOSTICO",
                HeaderText = "Diagnóstico",
                Width = 200,
                DefaultCellStyle = new DataGridViewCellStyle() { WrapMode = DataGridViewTriState.True }
            });

            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "TRATAMIENTO",
                DataPropertyName = "TRATAMIENTO",
                HeaderText = "Tratamiento",
                Width = 200,
                DefaultCellStyle = new DataGridViewCellStyle() { WrapMode = DataGridViewTriState.True }
            });
        }
        private void CargarHistorialMedico()
        {
            var dtHistorial = objHistorial.ObtenerHistorialPorMascota(idMascotaSeleccionada);
            dgvHistorial.DataSource = dtHistorial;

            // Contar servicios únicos
            var serviciosUnicos = dtHistorial.DefaultView.ToTable(true, "NOMBRE_SERVICIO");
            lblTotalRegistros.Text = $"Total atenciones: {dtHistorial.Rows.Count} (Servicios: {serviciosUnicos.Rows.Count})";

            ColorearFilasPorServicio();
        }

        private void ConfigurarDataGridViewFichaMedica()
        {
            dgvFichaMedica.AutoGenerateColumns = false;
            dgvFichaMedica.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvFichaMedica.Columns.Clear();

            dgvFichaMedica.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ALERGIAS",
                DataPropertyName = "ALERGIAS",
                HeaderText = "Alergias",
                Width = 200
            });

            dgvFichaMedica.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ENFERMEDADES_CRONICAS",
                DataPropertyName = "ENFERMEDADES_CRONICAS",
                HeaderText = "Enfermedades Crónicas",
                Width = 200
            });

            dgvFichaMedica.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "OBSERVACIONES",
                DataPropertyName = "OBSERVACIONES",
                HeaderText = "Observaciones",
                Width = 300
            });
        }

        private void BtnBuscarMascota_Click(object sender, EventArgs e)
        {
            using (var frm = new frmBuscarMascota())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    idMascotaSeleccionada = frm.MascotaSeleccionada.Id;
                    idClienteSeleccionado = frm.MascotaSeleccionada.IdCliente;

                    CargarDatosMascota();
                    CargarHistorialMedico();
                    CargarFichaMedica();
                    CargarVacunas(idMascotaSeleccionada);
                }
            }
        }

        private void CargarDatosMascota()
        {
            var dtMascota = objMascota.ObtenerMascotaPorId(idMascotaSeleccionada);

            if (dtMascota.Rows.Count > 0)
            {
                var row = dtMascota.Rows[0];

                lblNombreMascota.Text = row["NOMBRE"].ToString();
                lblEspecie.Text = row["ESPECIE"].ToString();
                lblRaza.Text = row["RAZA"].ToString();
                lblSexo.Text = row["SEXO"].ToString() == "M" ? "Macho" : "Hembra";
                lblFechaNacimiento.Text = Convert.ToDateTime(row["FECHA_NACIMIENTO"]).ToString("dd/MM/yyyy");

                lblNombreCliente.Text = row["NOMBRE_DUENO"].ToString();
                lblCedulaCliente.Text = row["CEDULA_CLIENTE"].ToString();
                lblTelefonoCliente.Text = row["TELEFONO_CLIENTE"].ToString();

                // Cargar la foto de la mascota
                byte[] fotoBytes = objMascota.ObtenerFotoMascota(idMascotaSeleccionada);
                if (fotoBytes != null && fotoBytes.Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(fotoBytes))
                    {
                        picFotoMascota.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    picFotoMascota.Image = null; 
                }
            }
        }


       

        private void ColorearFilasPorServicio()
        {
            Dictionary<string, Color> servicioColores = new Dictionary<string, Color>();
            Color[] colores = new Color[]
            {
        Color.LightBlue, Color.LightGreen, Color.LightYellow,
        Color.MistyRose, Color.LightPink, Color.LightCyan,
        Color.Lavender, Color.Khaki, Color.Thistle
            };

            int colorIndex = 0;

            foreach (DataGridViewRow row in dgvHistorial.Rows)
            {
                string servicio = row.Cells["NOMBRE_SERVICIO"].Value?.ToString();

                if (!string.IsNullOrEmpty(servicio))
                {
                    if (!servicioColores.ContainsKey(servicio))
                    {
                        servicioColores[servicio] = colores[colorIndex % colores.Length];
                        colorIndex++;
                    }

                    row.DefaultCellStyle.BackColor = servicioColores[servicio];
                }
            }
        }

        private void CargarFichaMedica()
        {
            var dtFichaMedica = objFichaMedica.ObtenerFichaMedica(idMascotaSeleccionada);
            dgvFichaMedica.DataSource = dtFichaMedica;

            // Si no existe ficha médica, mostrar mensaje
            if (dtFichaMedica.Rows.Count == 0)
            {
                MessageBox.Show("Esta mascota no tiene ficha médica registrada.", "Información",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void CargarVacunas(int idMascota)
        {
            try
            {
                var dtVacunas = objHistorial.ObtenerVacunasPorMascota(idMascota);
                dgvVacunas.DataSource = dtVacunas;
                lblTotalVacunas.Text = $"Total vacunas aplicadas: {dtVacunas.Rows.Count}";

                // Resaltar vacunas próximas a vencer
                foreach (DataGridViewRow row in dgvVacunas.Rows)
                {
                    if (row.Cells["FECHA_PROXIMA"].Value != DBNull.Value)
                    {
                        DateTime fechaProxima = Convert.ToDateTime(row.Cells["FECHA_PROXIMA"].Value);
                        if (fechaProxima < DateTime.Now.AddDays(30))
                        {
                            row.DefaultCellStyle.BackColor = Color.LightSalmon;
                            row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar vacunas: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnActualizarFicha_Click(object sender, EventArgs e)
        {
            if (idMascotaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione una mascota primero.", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new frmEditarFichaMedica(idMascotaSeleccionada))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarFichaMedica();
                }
            }
        }



        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}