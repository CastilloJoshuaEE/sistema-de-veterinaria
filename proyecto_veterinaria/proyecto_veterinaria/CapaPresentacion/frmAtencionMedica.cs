using CapaDatos.Interface;
using CapaNegocio;
using System;
using System.Data;
using System.Windows.Forms;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmAtencionMedica : Form
    {
        private bool cargandoDatos = false;
        private bool eventosHabilitados = true;
        private CL_Servicio objServicio = new CL_Servicio();
        private CL_Veterinario objVeterinario = new CL_Veterinario();
        private CL_Cita objCita = new CL_Cita();
        private CL_Cliente objCliente = new CL_Cliente();
        private CL_Mascota objMascota = new CL_Mascota();
        private CL_AtencionMedica objAtencionMedica = new CL_AtencionMedica();
        private CL_Historial objHistorial = new CL_Historial();
        private CL_Instrumento objInstrumento = new CL_Instrumento();
        private CL_Medicamento objMedicamento = new CL_Medicamento();
        private int idServicioSeleccionado = 0;
        private int idVeterinarioSeleccionado = 0;
        private int idCitaSeleccionada = 0;
        private int idClienteSeleccionado = 0;
        private int idMascotaSeleccionada = 0;
        private string nombreUsuario;
        private int idUsuario;

        // Tablas para manejar los datos
        private DataTable mascotasConCita = new DataTable();
        private DataTable medicamentosRecetados = new DataTable();
        private DataTable instrumentosUsados = new DataTable();

        public frmAtencionMedica(string nombreUsuario, int idUsuario)
        {
            InitializeComponent();
            this.nombreUsuario = nombreUsuario;
            this.idUsuario = idUsuario;
        }

        private void frmAtencionMedica_Load(object sender, EventArgs e)
        {
            cargandoDatos = true;
            HabilitarEventos(false);

            ConfigurarDataTables();
            LimpiarFormulario();
            CargarServicios();
            CargarAtencionesMedicas();

            dtpFechaServicio.MinDate = new DateTime(2000, 1, 1);
            dtpFechaServicio.MaxDate = new DateTime(2100, 12, 31);
            ConfigurarControlesVacuna();
            HabilitarEventos(true);
            cargandoDatos = false;
        }
        private void ConfigurarControlesVacuna()
        {
            // Ocultar controles de vacuna inicialmente
            gbVacuna.Visible = false;

            // Configurar eventos
            cmbVacuna.SelectedIndexChanged += cmbVacuna_SelectedIndexChanged;
            dtpProximaAplicacion.ValueChanged += dtpProximaAplicacion_ValueChanged;
        }
        private void ConfigurarDataTables()
        {
            // Configurar DataTable para mascotas con cita
            mascotasConCita.Columns.Add("ID_MASCOTA", typeof(int));
            mascotasConCita.Columns.Add("NOMBRE", typeof(string));
            mascotasConCita.Columns.Add("ESPECIE", typeof(string));
            mascotasConCita.Columns.Add("RAZA", typeof(string));
            mascotasConCita.Columns.Add("ID_CITA", typeof(int));
            mascotasConCita.Columns.Add("ID_MASCOTA_CITA", typeof(int));

            // Configurar DataTable para medicamentos recetados
            medicamentosRecetados.Columns.Add("ID_MEDICAMENTO", typeof(int));
            medicamentosRecetados.Columns.Add("NOMBRE", typeof(string));
            medicamentosRecetados.Columns.Add("DESCRIPCION", typeof(string));
            medicamentosRecetados.Columns.Add("PRECIO", typeof(decimal));
            medicamentosRecetados.Columns.Add("DOSIS", typeof(string));
            medicamentosRecetados.Columns.Add("FRECUENCIA", typeof(string));
            medicamentosRecetados.Columns.Add("DURACION", typeof(string));

            // Configurar DataTable para instrumentos usados
            instrumentosUsados.Columns.Add("ID_INSTRUMENTO", typeof(int));
            instrumentosUsados.Columns.Add("NOMBRE", typeof(string));
            instrumentosUsados.Columns.Add("DESCRIPCION", typeof(string));
            instrumentosUsados.Columns.Add("COSTO_USO", typeof(decimal));
        }

        private void LimpiarSeleccionMascota()
        {
            idMascotaSeleccionada = 0;
            txtMascotaSeleccionada.Clear();
            txtDiagnostico.Clear();
            txtTratamiento.Clear();
            txtObservacionesServicio.Clear();
            medicamentosRecetados.Rows.Clear();
            instrumentosUsados.Rows.Clear();

            dgvMedicamentos.DataSource = null;
            dgvInstrumentos.DataSource = null;
        }

        private void ConfigurarControles()
        {
            ConfigurarDataGridViews();

            cmbServicio.SelectedIndexChanged += cmbServicio_SelectedIndexChanged;
            cmbVeterinario.SelectedIndexChanged += cmbVeterinario_SelectedIndexChanged;
            cmbCita.SelectedIndexChanged += cmbCita_SelectedIndexChanged;
            dgvMascotasConCita.CellClick += dgvMascotasConCita_CellClick;

            btnAgregarMedicamento.Click += btnAgregarMedicamento_Click;
            btnEliminarMedicamento.Click += btnEliminarMedicamento_Click;
            btnAgregarInstrumento.Click += btnAgregarInstrumento_Click;
            btnEliminarInstrumento.Click += btnEliminarInstrumento_Click;
            btnGuardarServicio.Click += btnGuardarServicio_Click;
            btnNuevo.Click += btnNuevo_Click;
            btnCancelar.Click += btnCancelar_Click;
        }

        private void ConfigurarDataGridViews()
        {
            dgvMascotasConCita.AutoGenerateColumns = false;
            dgvMascotasConCita.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMascotasConCita.DataSource = mascotasConCita;

            dgvMascotasConCita.Columns.Clear();

            dgvMascotasConCita.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_MASCOTA",
                DataPropertyName = "ID_MASCOTA",
                HeaderText = "ID",
                Visible = false
            });

            dgvMascotasConCita.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "NOMBRE",
                DataPropertyName = "NOMBRE",
                HeaderText = "Nombre"
            });

            dgvMascotasConCita.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ESPECIE",
                DataPropertyName = "ESPECIE",
                HeaderText = "Especie"
            });

            dgvMascotasConCita.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "RAZA",
                DataPropertyName = "RAZA",
                HeaderText = "Raza"
            });

            dgvMascotasConCita.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_CITA",
                DataPropertyName = "ID_CITA",
                HeaderText = "ID Cita",
                Visible = false
            });

            dgvMascotasConCita.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_MASCOTA_CITA",
                DataPropertyName = "ID_MASCOTA_CITA",
                HeaderText = "ID Asignación",
                Visible = false
            });

            // Configurar dgvMedicamentos
            dgvMedicamentos.AutoGenerateColumns = false;
            dgvMedicamentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicamentos.DataSource = medicamentosRecetados;

            dgvMedicamentos.Columns.Clear();

            dgvMedicamentos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_MEDICAMENTO",
                DataPropertyName = "ID_MEDICAMENTO",
                HeaderText = "ID",
                Visible = false
            });

            dgvMedicamentos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "NOMBRE",
                DataPropertyName = "NOMBRE",
                HeaderText = "Medicamento"
            });

            dgvMedicamentos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "PRECIO",
                DataPropertyName = "PRECIO",
                HeaderText = "Precio",
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "C2" }
            });

            dgvMedicamentos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "DOSIS",
                DataPropertyName = "DOSIS",
                HeaderText = "Dosis"
            });

            dgvMedicamentos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "FRECUENCIA",
                DataPropertyName = "FRECUENCIA",
                HeaderText = "Frecuencia"
            });

            // Configurar dgvInstrumentos
            dgvInstrumentos.AutoGenerateColumns = false;
            dgvInstrumentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInstrumentos.DataSource = instrumentosUsados;

            dgvInstrumentos.Columns.Clear();

            dgvInstrumentos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_INSTRUMENTO",
                DataPropertyName = "ID_INSTRUMENTO",
                HeaderText = "ID",
                Visible = false
            });

            dgvInstrumentos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "NOMBRE",
                DataPropertyName = "NOMBRE",
                HeaderText = "Instrumento"
            });

            dgvInstrumentos.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "COSTO_USO",
                DataPropertyName = "COSTO_USO",
                HeaderText = "Costo Uso",
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "C2" }
            });
        }

        private void CargarServicios()
        {
            cmbServicio.DataSource = objServicio.ObtenerServiciosActivos();
            cmbServicio.DisplayMember = "NOMBRE_SERVICIO";
            cmbServicio.ValueMember = "ID_SERVICIO";
            cmbServicio.SelectedIndex = -1;
        }

        private void CargarVeterinariosPorServicio(int idServicio)
        {
            if (idServicio <= 0) return;

            DataTable veterinarios = objServicio.ObtenerVeterinariosAsignados(idServicio);

            if (!veterinarios.Columns.Contains("NOMBRE_COMPLETO"))
                veterinarios.Columns.Add("NOMBRE_COMPLETO", typeof(string));

            foreach (DataRow row in veterinarios.Rows)
            {
                string nombre = row["NOMBRE"].ToString();
                string apellido = row["APELLIDO"].ToString();
                row["NOMBRE_COMPLETO"] = $"{nombre} {apellido}";
            }

            cmbVeterinario.DataSource = veterinarios;
            cmbVeterinario.DisplayMember = "NOMBRE_COMPLETO";
            cmbVeterinario.ValueMember = "ID_VETERINARIO";
            cmbVeterinario.SelectedIndex = -1;
        }

        private void CargarCitasPorServicioYVeterinario(int idServicio, int idVeterinario, string estado = "PENDIENTE")
        {
            if (idServicio <= 0 || idVeterinario <= 0) return;

            DataTable dtCitas = objCita.ObtenerCitasPorServicioYVeterinario(idServicio, idVeterinario, estado);
            cmbCita.DataSource = dtCitas;
            cmbCita.DisplayMember = "DESCRIPCION_CITA";
            cmbCita.ValueMember = "ID_CITA";
            cmbCita.SelectedIndex = -1;
        }
        private void CargarMascotasPorCita(int idCita)
        {
            if (idCita <= 0) return;

            mascotasConCita.Rows.Clear();

            // Obtener solo mascotas pendientes de atención usando el nuevo método
            var dtMascotas = objCita.ObtenerMascotasPendientesPorCita(idCita);

            if (dtMascotas != null && dtMascotas.Rows.Count > 0)
            {
                foreach (DataRow row in dtMascotas.Rows)
                {
                    mascotasConCita.Rows.Add(
                        row["ID_MASCOTA"],
                        row["NOMBRE"],
                        row["ESPECIE"],
                        row["RAZA"],
                        idCita,
                        row["ID_MASCOTA_CITA"]
                    );
                }
            }

            dgvMascotasConCita.DataSource = null;
            dgvMascotasConCita.DataSource = mascotasConCita;

            // Actualizar estado de la cita en la interfaz
            ActualizarEstadoCitaEnInterfaz(idCita);
        }

        private void ActualizarEstadoCitaEnInterfaz(int idCita)
        {
            // Verificar si quedan mascotas pendientes
            bool quedanMascotasPendientes = mascotasConCita.Rows.Count > 0;

            if (!quedanMascotasPendientes)
            {
                // Actualizar estado de la cita a COMPLETADA
                objCita.Id = idCitaSeleccionada;
                objCita.Estado = "COMPLETADA";
                if (objCita.ActualizarEstadoCita("COMPLETADA"))
                {
                    MessageBox.Show("Todas las mascotas han sido atendidas. La cita ha sido marcada como COMPLETADA.",
                        "Cita Completa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void LimpiarFormulario()
        {
            cargandoDatos = true;

            idServicioSeleccionado = 0;
            idVeterinarioSeleccionado = 0;
            idCitaSeleccionada = 0;
            idClienteSeleccionado = 0;
            idMascotaSeleccionada = 0;

            cmbServicio.SelectedIndex = -1;
            cmbVeterinario.DataSource = null;
            cmbVeterinario.Items.Clear();
            cmbCita.DataSource = null;
            cmbCita.Items.Clear();
            cmbCliente.DataSource = null;
            cmbCliente.Items.Clear();

            txtDiagnostico.Clear();
            txtTratamiento.Clear();
            txtObservacionesServicio.Clear();
            txtMascotaSeleccionada.Clear();
            mascotasConCita.Rows.Clear();
            medicamentosRecetados.Rows.Clear();
            instrumentosUsados.Rows.Clear();

            dgvMascotasConCita.DataSource = null;
            dgvMedicamentos.DataSource = null;
            dgvInstrumentos.DataSource = null;

            dtpFechaServicio.Value = DateTime.Now;

            cargandoDatos = false;
        }

        private void HabilitarEventos(bool habilitar)
        {
            eventosHabilitados = habilitar;
        }

        private void cmbServicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoDatos || !eventosHabilitados) return;

            if (cmbServicio.SelectedValue != null && int.TryParse(cmbServicio.SelectedValue.ToString(), out int idServicio))
            {
                idServicioSeleccionado = idServicio;
                CargarVeterinariosPorServicio(idServicioSeleccionado);

                // Mostrar/ocultar controles de vacuna si el servicio es "VACUNA"
                bool esVacuna = cmbServicio.Text.ToUpper() == "VACUNA";
                gbVacuna.Visible = esVacuna;

                if (esVacuna)
                {
                    CargarVacunasDisponibles();
                }
            }
            else
            {
                idServicioSeleccionado = 0;
                cmbVeterinario.DataSource = null;
                cmbVeterinario.Items.Clear();
                gbVacuna.Visible = false;
            }
        }
        private void CargarVacunasDisponibles()
        {
            DataTable dtVacunas = objAtencionMedica.ObtenerVacunasDisponibles();
            cmbVacuna.DataSource = dtVacunas;
            cmbVacuna.DisplayMember = "NOMBRE";
            cmbVacuna.ValueMember = "NOMBRE"; // Usamos el nombre como valor
            cmbVacuna.SelectedIndex = -1;
        }
        private void cmbVacuna_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoDatos || !eventosHabilitados || cmbVacuna.SelectedIndex < 0) return;

            if (cmbVacuna.SelectedValue != null)
            {
                string nombreVacuna = cmbVacuna.SelectedValue.ToString();
                DataRowView selectedRow = cmbVacuna.SelectedItem as DataRowView;

                if (selectedRow != null)
                {
                    // Mostrar información de la vacuna seleccionada
                    txtNombreVacuna.Text = selectedRow["NOMBRE"].ToString();
                    txtDescripcionVacuna.Text = selectedRow["DESCRIPCION"].ToString();
                    txtPeriodoMeses.Text = selectedRow["PERIODO_MESES"].ToString();

                    // Establecer fecha de aplicación (igual a la fecha del servicio)
                    dtpFechaAplicacion.Value = dtpFechaServicio.Value;

                    // Calcular fecha próxima
                    int periodoMeses = Convert.ToInt32(selectedRow["PERIODO_MESES"]);
                    dtpProximaAplicacion.Value = dtpFechaServicio.Value.AddMonths(periodoMeses);

                    // Verificar si la mascota ya tiene esta vacuna
                    if (idMascotaSeleccionada > 0)
                    {
                        VerificarVacunaExistente(idMascotaSeleccionada, nombreVacuna);
                    }
                }
            }
        }

        private void VerificarVacunaExistente(int idMascota, string nombreVacuna)
        {
            DataTable dtVacunaExistente = objAtencionMedica.VerificarVacunaAplicada(idMascota, nombreVacuna);

            if (dtVacunaExistente.Rows.Count > 0)
            {
                DateTime fechaProxima = Convert.ToDateTime(dtVacunaExistente.Rows[0]["FECHA_PROXIMA"]);

                var resultado = MessageBox.Show(
                    $"Esta mascota ya tiene registrada esta vacuna. La próxima aplicación es el {fechaProxima.ToShortDateString()}. " +
                    "¿Desea actualizar el registro de vacunación?",
                    "Vacuna existente",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    // Cargar datos existentes para edición
                    objAtencionMedica.IdVacuna = Convert.ToInt32(dtVacunaExistente.Rows[0]["ID_VACUNA"]);
                    dtpFechaAplicacion.Value = Convert.ToDateTime(dtVacunaExistente.Rows[0]["FECHA_APLICACION"]);
                    dtpProximaAplicacion.Value = fechaProxima;
                }
            }
        }

        private void dtpProximaAplicacion_ValueChanged(object sender, EventArgs e)
        {
            if (dtpFechaAplicacion.Value >= dtpProximaAplicacion.Value)
            {
                MessageBox.Show("La fecha de próxima aplicación debe ser posterior a la fecha de aplicación actual",
                               "Error en fechas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dtpProximaAplicacion.Value = dtpFechaAplicacion.Value.AddMonths(1);
            }
        }

        private void cmbVeterinario_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoDatos || !eventosHabilitados) return;

            if (cmbVeterinario.SelectedValue != null && int.TryParse(cmbVeterinario.SelectedValue.ToString(), out int idVeterinario))
            {
                idVeterinarioSeleccionado = idVeterinario;
                CargarCitasPorServicioYVeterinario(idServicioSeleccionado, idVeterinarioSeleccionado);
            }
            else
            {
                idVeterinarioSeleccionado = 0;
                cmbCita.DataSource = null;
                cmbCita.Items.Clear();
            }
        }

        private void cmbCita_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoDatos || !eventosHabilitados) return;

            if (cmbCita.SelectedValue != null && int.TryParse(cmbCita.SelectedValue.ToString(), out int idCita))
            {
                idCitaSeleccionada = idCita;
                CargarMascotasPorCita(idCitaSeleccionada);

                // Obtener datos del cliente asociado a la cita
                var dtCita = objCita.ObtenerCitaCompleta(idCitaSeleccionada);
                if (dtCita != null && dtCita.Rows.Count > 0)
                {
                    idClienteSeleccionado = Convert.ToInt32(dtCita.Rows[0]["ID_CLIENTE"]);

                    var dtCliente = objCliente.ObtenerClientePorId(idClienteSeleccionado);
                    cmbCliente.DataSource = dtCliente;
                    cmbCliente.DisplayMember = "CEDULA";
                    cmbCliente.ValueMember = "ID_CLIENTE";
                    cmbCliente.SelectedIndex = -1;
                }
            }
            else
            {
                idCitaSeleccionada = 0;
                idClienteSeleccionado = 0;
                mascotasConCita.Rows.Clear();
                dgvMascotasConCita.DataSource = null;

                cmbCliente.DataSource = null;
                cmbCliente.Items.Clear();
            }
        }

        private void dgvMascotasConCita_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            idMascotaSeleccionada = Convert.ToInt32(dgvMascotasConCita.Rows[e.RowIndex].Cells["ID_MASCOTA"].Value);

            var dtMascota = objMascota.ObtenerMascotaPorId(idMascotaSeleccionada);
            if (dtMascota != null && dtMascota.Rows.Count > 0)
            {
                txtMascotaSeleccionada.Text = $"{dtMascota.Rows[0]["NOMBRE"]} - {dtMascota.Rows[0]["ESPECIE"]}";
            }
        }

        private void btnAgregarMedicamento_Click(object sender, EventArgs e)
        {
            frmBuscarMedicamento frm = new frmBuscarMedicamento();
            if (frm.ShowDialog() == DialogResult.OK && frm.MedicamentoSeleccionado != null)
            {
                foreach (DataRow row in medicamentosRecetados.Rows)
                {
                    if (Convert.ToInt32(row["ID_MEDICAMENTO"]) == frm.MedicamentoSeleccionado.Id)
                    {
                        MessageBox.Show("Este medicamento ya ha sido agregado", "Advertencia",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                medicamentosRecetados.Rows.Add(
                    frm.MedicamentoSeleccionado.Id,
                    frm.MedicamentoSeleccionado.Nombre,
                    frm.MedicamentoSeleccionado.Descripcion,
                    frm.MedicamentoSeleccionado.Precio,
                    frm.MedicamentoSeleccionado.Dosis,
                    frm.MedicamentoSeleccionado.Frecuencia,
                    frm.MedicamentoSeleccionado.Duracion
                );

                dgvMedicamentos.DataSource = null;
                dgvMedicamentos.DataSource = medicamentosRecetados;
            }
        }

        private void btnEliminarMedicamento_Click(object sender, EventArgs e)
        {
            if (dgvMedicamentos.SelectedRows.Count == 0) return;

            foreach (DataGridViewRow row in dgvMedicamentos.SelectedRows)
            {
                medicamentosRecetados.Rows.RemoveAt(row.Index);
            }

            dgvMedicamentos.DataSource = null;
            dgvMedicamentos.DataSource = medicamentosRecetados;
        }

        private void btnAgregarInstrumento_Click(object sender, EventArgs e)
        {
            frmBuscarInstrumento frm = new frmBuscarInstrumento();
            if (frm.ShowDialog() == DialogResult.OK && frm.InstrumentoSeleccionado != null)
            {
                foreach (DataRow row in instrumentosUsados.Rows)
                {
                    if (Convert.ToInt32(row["ID_INSTRUMENTO"]) == frm.InstrumentoSeleccionado.Id)
                    {
                        MessageBox.Show("Este instrumento ya ha sido agregado", "Advertencia",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                instrumentosUsados.Rows.Add(
                    frm.InstrumentoSeleccionado.Id,
                    frm.InstrumentoSeleccionado.Nombre,
                    frm.InstrumentoSeleccionado.Descripcion,
                    frm.InstrumentoSeleccionado.CostoUso
                );

                dgvInstrumentos.DataSource = null;
                dgvInstrumentos.DataSource = instrumentosUsados;
            }
        }

        private void btnEliminarInstrumento_Click(object sender, EventArgs e)
        {
            if (dgvInstrumentos.SelectedRows.Count == 0) return;

            foreach (DataGridViewRow row in dgvInstrumentos.SelectedRows)
            {
                instrumentosUsados.Rows.RemoveAt(row.Index);
            }

            dgvInstrumentos.DataSource = null;
            dgvInstrumentos.DataSource = instrumentosUsados;
        }

        private void btnGuardarServicio_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            try
            {
                // 1) Guardar la atención médica
                int idAtencionMedica = GuardarAtencionMedica();
                if (idAtencionMedica <= 0)
                {
                    MessageBox.Show("Error al guardar la atención médica", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (gbVacuna.Visible && cmbVacuna.SelectedIndex >= 0)
                {
                    GuardarVacunaAplicada(idAtencionMedica);
                }

                // 2) Guardar medicamentos recetados
                foreach (DataRow row in medicamentosRecetados.Rows)
                {
                    int idMed = Convert.ToInt32(row["ID_MEDICAMENTO"]);
                    string dosis = row["DOSIS"].ToString();
                    string freq = row["FRECUENCIA"].ToString();
                    string dur = row["DURACION"].ToString();

                    objMedicamento.GuardarMedicamentoRecetado(idAtencionMedica, idMed, dosis, freq, dur);
                }

                // 3) Guardar instrumentos usados
                foreach (DataRow row in instrumentosUsados.Rows)
                {
                    int idInst = Convert.ToInt32(row["ID_INSTRUMENTO"]);
                    objInstrumento.GuardarInstrumentoUsado(idAtencionMedica, idInst);
                }

                // 4) Registrar en historial
                RegistrarHistorialMedico(idMascotaSeleccionada, idCitaSeleccionada, idAtencionMedica);

                // 5) Generar factura para esta atención
                GenerarFactura(idAtencionMedica);

                // 6) Recargar mascotas pendientes (ahora no mostrará la mascota recién atendida)
                CargarMascotasPorCita(idCitaSeleccionada);

                // 7) Limpiar datos de la mascota actual
                LimpiarDatosMascota();

                // 8) Verificar si quedan mascotas pendientes
                if (mascotasConCita.Rows.Count == 0)
                {
                    MessageBox.Show("¡Todas las mascotas de esta cita han sido atendidas!",
                        "Cita Completa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                }
                else
                {
                    var resp = MessageBox.Show(
                        "Procesando atención médica..... ¿Desea continuar con otra(s) mascota de esta cita?",
                        "Mascotas pendientes", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resp != DialogResult.Yes)
                    {
                        LimpiarFormulario();
                    }
                }

                CargarAtencionesMedicas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la atención médica: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GuardarAtencionMedica()
        {
            objAtencionMedica.IdCita = idCitaSeleccionada;
            objAtencionMedica.IdMascota = idMascotaSeleccionada;
            objAtencionMedica.IdVeterinario = idVeterinarioSeleccionado;
            objAtencionMedica.Fecha = dtpFechaServicio.Value;
            objAtencionMedica.Diagnostico = txtDiagnostico.Text;
            objAtencionMedica.Tratamiento = txtTratamiento.Text;
            objAtencionMedica.Observaciones = txtObservacionesServicio.Text;

           
            return objAtencionMedica.GuardarAtencionMedica();
            }
        private void GuardarVacunaAplicada(int idAtencionMedica)
        {
            objAtencionMedica.NombreVacuna = txtNombreVacuna.Text;
            objAtencionMedica.DescripcionVacuna = txtDescripcionVacuna.Text;
            objAtencionMedica.PeriodoMeses = Convert.ToInt32(txtPeriodoMeses.Text);
            objAtencionMedica.FechaAplicacionVacuna = dtpFechaAplicacion.Value;
            objAtencionMedica.FechaProximaVacuna = dtpProximaAplicacion.Value;

            if (objAtencionMedica.IdVacuna > 0)
            {
                // Actualizar vacuna existente
                if (objAtencionMedica.ActualizarVacunaAplicada())
                {
                    MessageBox.Show("Registro de vacuna actualizado correctamente", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                // Registrar nueva vacuna
                int idVacuna = objAtencionMedica.RegistrarVacunaAplicada();
                if (idVacuna > 0)
                {
                    MessageBox.Show("Vacuna registrada correctamente", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private bool RegistrarHistorialMedico(int idMascota, int idCita, int idAtencionMedica)
        {
            try
            {
                CL_Historial objHistorial = new CL_Historial();
                objHistorial.IdMascota = idMascota;
                objHistorial.IdCita = idCita;
                objHistorial.IdAtencionMedica = idAtencionMedica;

                return objHistorial.RegistrarHistorialMedico(idMascota, idCita, idAtencionMedica);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar en el historial médico: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void LimpiarDatosMascota()
        {
            idMascotaSeleccionada = 0;
            txtMascotaSeleccionada.Clear();
            txtDiagnostico.Clear();
            txtTratamiento.Clear();
            txtObservacionesServicio.Clear();
            medicamentosRecetados.Rows.Clear();
            instrumentosUsados.Rows.Clear();

            dgvMedicamentos.DataSource = null;
            dgvInstrumentos.DataSource = null;

            dgvMascotasConCita.DataSource = null;
            dgvMascotasConCita.DataSource = mascotasConCita;
        }

        private bool ValidarDatos()
        {
            if (idServicioSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un servicio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbServicio.Focus();
                return false;
            }

            if (idVeterinarioSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un veterinario", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbVeterinario.Focus();
                return false;
            }

            if (idCitaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione una cita", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCita.Focus();
                return false;
            }

            if (idMascotaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione una mascota", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvMascotasConCita.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiagnostico.Text))
            {
                MessageBox.Show("Ingrese un diagnóstico", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiagnostico.Focus();
                return false;
            }

            return true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GenerarFactura(int idAtencionMedica)
        {
            try
            {
                decimal totalAPagar = CalcularTotalAtencion(idAtencionMedica);
                frmMetodoPago frmPago = new frmMetodoPago(totalAPagar);
                frmPago.Tag = idAtencionMedica;

                if (frmPago.ShowDialog() == DialogResult.OK)
                {
                    CL_Factura objFactura = new CL_Factura();
                    int idFactura = objFactura.GenerarFacturaAtencion(
                        idAtencionMedica,
                        frmPago.MetodoPago,
                        frmPago.CuentaOrigen,
                        frmPago.CuentaDestino
                    );

                    if (idFactura > 0)
                    {
                        frmDetalleFactura frmDetalle = new frmDetalleFactura(idFactura);
                        frmDetalle.ShowDialog();
                    }
                }
                else
                {
                    if (objAtencionMedica.EliminarAtencionMedica(idAtencionMedica))
                    {
                        MessageBox.Show("Operación cancelada. No se registró la atención médica.",
                            "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Operación cancelada. No se registró la atención médica.",
                                                   "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar factura: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal CalcularTotalAtencion(int idAtencionMedica)
        {
            decimal total = 0;

            try
            {
                // Obtener el precio del servicio
                var dtAtencion = objAtencionMedica.ObtenerDetallesAtencionMedica(idAtencionMedica);
                if (dtAtencion.Rows.Count > 0)
                {
                    int idServicio = Convert.ToInt32(dtAtencion.Rows[0]["ID_SERVICIO"]);
                    var dtServicio = objServicio.ObtenerServicioPorId(idServicio);
                    if (dtServicio.Rows.Count > 0)
                    {
                        total += Convert.ToDecimal(dtServicio.Rows[0]["PRECIO"]);
                    }
                }

                // Sumar medicamentos
                var dtMedicamentos = objMedicamento.ObtenerMedicamentosPorAtencion(idAtencionMedica);
                foreach (DataRow row in dtMedicamentos.Rows)
                {
                    total += Convert.ToDecimal(row["PRECIO"]);
                }

                // Sumar instrumentos
                var dtInstrumentos = objInstrumento.ObtenerInstrumentosPorAtencion(idAtencionMedica);
                foreach (DataRow row in dtInstrumentos.Rows)
                {
                    total += Convert.ToDecimal(row["COSTO_USO"]);
                }

                // Añadir IVA (12%)
                total *= 1.12m;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al calcular total: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return total;
        }

        private void CargarAtencionesMedicas()
        {
            try
            {
                DataTable dtAtenciones = objAtencionMedica.ObtenerTodasAtencionesMedicas();

                dgvAtencionMedica.AutoGenerateColumns = false;
                dgvAtencionMedica.DataSource = dtAtenciones;

                if (dgvAtencionMedica.Columns.Count == 0)
                {
                    dgvAtencionMedica.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        Name = "ID_ATENCION_MEDICA",
                        DataPropertyName = "ID_ATENCION_MEDICA",
                        HeaderText = "ID",
                        Visible = false
                    });

                    dgvAtencionMedica.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        Name = "MASCOTA",
                        DataPropertyName = "NOMBRE_MASCOTA",
                        HeaderText = "Mascota"
                    });

                    dgvAtencionMedica.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        Name = "VETERINARIO",
                        DataPropertyName = "NOMBRE_VETERINARIO",
                        HeaderText = "Veterinario"
                    });

                    dgvAtencionMedica.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        Name = "FECHA",
                        DataPropertyName = "FECHA",
                        HeaderText = "Fecha",
                        DefaultCellStyle = new DataGridViewCellStyle() { Format = "dd/MM/yyyy HH:mm" }
                    });

                    dgvAtencionMedica.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        Name = "DIAGNOSTICO",
                        DataPropertyName = "DIAGNOSTICO",
                        HeaderText = "Diagnóstico",
                        Width = 200
                    });

                    dgvAtencionMedica.CellClick += dgvAtencionMedica_CellClick;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar atenciones médicas: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAtencionMedica_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int idAtencion = Convert.ToInt32(dgvAtencionMedica.Rows[e.RowIndex].Cells["ID_ATENCION_MEDICA"].Value);

                DataTable dtDetalles = objAtencionMedica.ObtenerDetallesAtencionMedica(idAtencion);

                if (dtDetalles.Rows.Count > 0)
                {
                    DataRow row = dtDetalles.Rows[0];

                    string mensaje = $"Mascota: {row["NOMBRE_MASCOTA"]}\n" +
                                    $"Especie: {row["ESPECIE"]}\n" +
                                    $"Raza: {row["RAZA"]}\n" +
                                    $"Veterinario: {row["NOMBRE_VETERINARIO"]}\n" +
                                    $"Fecha: {Convert.ToDateTime(row["FECHA"]).ToString("dd/MM/yyyy HH:mm")}\n" +
                                    $"Diagnóstico: {row["DIAGNOSTICO"]}\n" +
                                    $"Tratamiento: {row["TRATAMIENTO"]}\n" +
                                    $"Observaciones: {row["OBSERVACIONES"]}";

                    DataTable dtMedicamentos = objMedicamento.ObtenerMedicamentosPorAtencion(idAtencion);
                    if (dtMedicamentos.Rows.Count > 0)
                    {
                        mensaje += "\n\nMedicamentos Recetados:";
                        foreach (DataRow medRow in dtMedicamentos.Rows)
                        {
                            mensaje += $"\n- {medRow["NOMBRE"]}: {medRow["DOSIS"]} unidades cada {medRow["FRECUENCIA"]} veces, durante {medRow["DURACION"]} días";
                        }
                    }

                    DataTable dtInstrumentos = objInstrumento.ObtenerInstrumentosPorAtencion(idAtencion);
                    if (dtInstrumentos.Rows.Count > 0)
                    {
                        mensaje += "\n\nInstrumentos Usados:";
                        foreach (DataRow insRow in dtInstrumentos.Rows)
                        {
                            mensaje += $"\n- {insRow["NOMBRE"]}";
                        }
                    }

                    MessageBox.Show(mensaje, "Detalles de Atención Médica",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mostrar detalles: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void btnHistorialMedico_Click(object sender, EventArgs e)
        {
            frmHistorialMedico ventanaHistorialMedico = new frmHistorialMedico();
            ventanaHistorialMedico.ShowDialog();
        }
    }
}