using CapaDatos.Interface;
using CapaNegocio;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class frmCita : Form
    {
        private bool cargandoDatos = false;
        private bool eventosHabilitados = true;
        private CL_Cita objCita = new CL_Cita();
        private CL_Cliente objCliente = new CL_Cliente();
        private CL_Mascota objMascota = new CL_Mascota();
        private CL_Servicio objServicio = new CL_Servicio();
        private int idCitaSeleccionada = 0;
        private string nombreUsuario;
        private int idUsuario;

        // Listas para manejar las mascotas sin enlace directo a DataGridView
        private DataTable mascotasDisponibles = new DataTable();
        private DataTable mascotasAsignadas = new DataTable();

        public frmCita(string nombreUsuario, int idUsuario)
        {
            InitializeComponent();
            this.nombreUsuario = nombreUsuario;
            this.idUsuario = idUsuario;
        }

        private void frmCita_Load(object sender, EventArgs e)
        {
            cargandoDatos = true;
            HabilitarEventos(false);

            ConfigurarDataTablesMascotas();
            CargarEstados();
            LimpiarFormulario();
            CargarClientes();
            CargarServicios();

            dtpHoraCita.Format = DateTimePickerFormat.Time;
            dtpHoraCita.ShowUpDown = true;

            CargarTodasLasCitas();

            // Evitar selección automática de la primera fila
            dgvCitas.ClearSelection();

            dgvMascotasDisponibles.DataSource = null;
            dgvMascotasAsignadas.DataSource = null;

            dtpFechaCita.MinDate = new DateTime(2000, 1, 1);
            dtpFechaCita.MaxDate = new DateTime(2100, 12, 31);

            cmbTipoVacuna.Visible = false;
            lblTipoVacuna.Visible = false;

            ConfigurarDataGridViewsMascotas();

            // Suscribir al evento CellClick
            dgvCitas.CellClick += dgvCitas_CellClick;

            HabilitarEventos(true);
            cargandoDatos = false;
        }

        private void ConfigurarDataTablesMascotas()
        {
            // Configurar DataTable para mascotas disponibles
            mascotasDisponibles.Columns.Add("ID_MASCOTA", typeof(int));
            mascotasDisponibles.Columns.Add("NOMBRE", typeof(string));
            mascotasDisponibles.Columns.Add("ESPECIE", typeof(string));
            mascotasDisponibles.Columns.Add("RAZA", typeof(string));

            // Configurar DataTable para mascotas asignadas
            mascotasAsignadas.Columns.Add("ID_MASCOTA_CITA", typeof(int));
            mascotasAsignadas.Columns.Add("ID_MASCOTA", typeof(int));
            mascotasAsignadas.Columns.Add("NOMBRE", typeof(string));
            mascotasAsignadas.Columns.Add("ESPECIE", typeof(string));
            mascotasAsignadas.Columns.Add("RAZA", typeof(string));
        }

        private void ConfigurarDataGridViewsMascotas()
        {
            // Configurar dgvMascotasDisponibles
            dgvMascotasDisponibles.AutoGenerateColumns = false;
            dgvMascotasDisponibles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMascotasDisponibles.MultiSelect = true;
            dgvMascotasDisponibles.DataSource = mascotasDisponibles;

            dgvMascotasDisponibles.Columns.Clear();

            dgvMascotasDisponibles.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_MASCOTA",
                DataPropertyName = "ID_MASCOTA",
                HeaderText = "ID",
                Visible = false
            });

            dgvMascotasDisponibles.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "NOMBRE",
                DataPropertyName = "NOMBRE",
                HeaderText = "Nombre"
            });

            dgvMascotasDisponibles.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ESPECIE",
                DataPropertyName = "ESPECIE",
                HeaderText = "Especie"
            });

            dgvMascotasDisponibles.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "RAZA",
                DataPropertyName = "RAZA",
                HeaderText = "Raza"
            });

            // Configurar dgvMascotasAsignadas
            dgvMascotasAsignadas.AutoGenerateColumns = false;
            dgvMascotasAsignadas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMascotasAsignadas.MultiSelect = true;
            dgvMascotasAsignadas.DataSource = mascotasAsignadas;

            dgvMascotasAsignadas.Columns.Clear();

            dgvMascotasAsignadas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_MASCOTA_CITA",
                DataPropertyName = "ID_MASCOTA_CITA",
                HeaderText = "ID Asignación",
                Visible = false
            });

            dgvMascotasAsignadas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ID_MASCOTA",
                DataPropertyName = "ID_MASCOTA",
                HeaderText = "ID",
                Visible = false
            });

            dgvMascotasAsignadas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "NOMBRE",
                DataPropertyName = "NOMBRE",
                HeaderText = "Nombre"
            });

            dgvMascotasAsignadas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "ESPECIE",
                DataPropertyName = "ESPECIE",
                HeaderText = "Especie"
            });

            dgvMascotasAsignadas.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "RAZA",
                DataPropertyName = "RAZA",
                HeaderText = "Raza"
            });
        }

        private void CargarEstados()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("PENDIENTE");
            cmbEstado.Items.Add("COMPLETADA");
            cmbEstado.Items.Add("CANCELADA");
            cmbEstado.SelectedIndex = 0;
        }

        private void CargarClientes()
        {
            cmbCliente.DataSource = objCliente.ObtenerClientes();
            cmbCliente.DisplayMember = "CEDULA";
            cmbCliente.ValueMember = "ID_CLIENTE";
            cmbCliente.SelectedIndex = -1;
        }

        private void CargarServicios()
        {
            cmbServicio.DataSource = objServicio.ObtenerServicios();
            cmbServicio.DisplayMember = "NOMBRE_SERVICIO";
            cmbServicio.ValueMember = "ID_SERVICIO";
            cmbServicio.SelectedIndex = -1;
        }

        private void CargarTiposVacuna()
        {
            cmbTipoVacuna.Items.Clear();
            cmbTipoVacuna.Items.Add("Antirrábica");
            cmbTipoVacuna.Items.Add("Polivalente (V5 o V8)");
            cmbTipoVacuna.Items.Add("Leucemia Felina");
            cmbTipoVacuna.Items.Add("Moquillo");
            cmbTipoVacuna.Items.Add("Parvovirus");
            cmbTipoVacuna.SelectedIndex = 0;
        }

        private void CargarMascotasDisponibles(int idCliente)
        {
            if (idCliente <= 0) return;

            // Limpiar DataTable existente
            mascotasDisponibles.Rows.Clear();

            // Obtener mascotas del cliente
            var dtMascotas = objMascota.ObtenerMascotasPorCliente(idCliente);
            if (dtMascotas == null || dtMascotas.Rows.Count == 0) return;

            // Filtrar mascotas que no están ya asignadas
            var mascotasAsignadasIds = mascotasAsignadas.AsEnumerable()
                .Select(r => r.Field<int>("ID_MASCOTA"))
                .ToList();

            foreach (DataRow row in dtMascotas.Rows)
            {
                int idMascota = Convert.ToInt32(row["ID_MASCOTA"]);

                if (!mascotasAsignadasIds.Contains(idMascota))
                {
                    mascotasDisponibles.Rows.Add(
                        idMascota,
                        row["NOMBRE"],
                        row["ESPECIE"],
                        row["RAZA"]
                    );
                }
            }

            // Actualizar el DataGridView
            dgvMascotasDisponibles.DataSource = null;
            dgvMascotasDisponibles.DataSource = mascotasDisponibles;
        }

        private void CargarMascotasAsignadas(int idCita)
        {
            if (idCita <= 0) return;

            // Limpiar DataTable existente
            mascotasAsignadas.Rows.Clear();

            // Obtener mascotas asignadas a la cita
            var dtMascotas = objCita.ObtenerMascotasAsignadas(idCita);
            if (dtMascotas == null || dtMascotas.Rows.Count == 0) return;

            foreach (DataRow row in dtMascotas.Rows)
            {
                mascotasAsignadas.Rows.Add(
                    row["ID_MASCOTA_CITA"],
                    row["ID_MASCOTA"],
                    row["NOMBRE"],
                    row["ESPECIE"],
                    row["RAZA"]
                );
            }

            // Actualizar el DataGridView
            dgvMascotasAsignadas.DataSource = null;
            dgvMascotasAsignadas.DataSource = mascotasAsignadas;
        }

        private void CargarTodasLasCitas()
        {
            cargandoDatos = true;
            HabilitarEventos(false);

            DataTable dtCitas = objCita.ObtenerTodasLasCitas();
            dgvCitas.DataSource = dtCitas;
            ConfigurarGridCitas();

            // Limpiar selección y asegurar que no haya fila seleccionada
            dgvCitas.ClearSelection();

            HabilitarEventos(true);
            cargandoDatos = false;
        }

        private void ConfigurarGridCitas()
        {
            if (dgvCitas.Columns.Count > 0)
            {
                dgvCitas.Columns["ID_CITA"].HeaderText = "ID Cita";
                dgvCitas.Columns["ID_CLIENTE"].HeaderText = "ID Cliente";
                dgvCitas.Columns["NOMBRE_CLIENTE"].HeaderText = "Cliente";
                dgvCitas.Columns["ID_SERVICIO"].HeaderText = "ID Servicio";
                dgvCitas.Columns["NOMBRE_SERVICIO"].HeaderText = "Servicio";
                dgvCitas.Columns["FECHA_HORA"].HeaderText = "Fecha y Hora";
                dgvCitas.Columns["ESTADO"].HeaderText = "Estado";
                dgvCitas.Columns["OBSERVACIONES"].HeaderText = "Observaciones";

                dgvCitas.Columns["FECHA_HORA"].DefaultCellStyle.Format = "g";

                dgvCitas.Columns["ID_CLIENTE"].Visible = false;
                dgvCitas.Columns["ID_SERVICIO"].Visible = false;
            }
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoDatos || !eventosHabilitados) return;

            // Limpiar las tablas de mascotas
            mascotasDisponibles.Rows.Clear();
            mascotasAsignadas.Rows.Clear();

            if (cmbCliente.SelectedValue != null && int.TryParse(cmbCliente.SelectedValue.ToString(), out int idCliente))
            {
                CargarMascotasDisponibles(idCliente);

                DataTable dtCliente = objCliente.ObtenerClientePorId(idCliente);
                if (dtCliente.Rows.Count > 0)
                {
                    txtCedula.Text = dtCliente.Rows[0]["CEDULA"].ToString();
                    txtNombreCliente.Text = dtCliente.Rows[0]["NOMBRE"].ToString();
                    txtApellidoCliente.Text = dtCliente.Rows[0]["APELLIDO"].ToString();
                }
            }
            else
            {
                LimpiarDatosCliente();
            }

            // Actualizar los DataGridViews
            dgvMascotasDisponibles.DataSource = null;
            dgvMascotasDisponibles.DataSource = mascotasDisponibles;

            dgvMascotasAsignadas.DataSource = null;
            dgvMascotasAsignadas.DataSource = mascotasAsignadas;
        }

        private void cmbServicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoDatos || !eventosHabilitados) return;

            if (cmbServicio.SelectedValue != null && int.TryParse(cmbServicio.SelectedValue.ToString(), out int idServicio))
            {
                DataTable dtServicio = objServicio.ObtenerServicioPorId(idServicio);
                if (dtServicio.Rows.Count > 0)
                {
                    string nombreServicio = dtServicio.Rows[0]["NOMBRE_SERVICIO"].ToString();
                    bool esVacuna = nombreServicio.Equals("Vacuna", StringComparison.OrdinalIgnoreCase);
                    cmbTipoVacuna.Visible = esVacuna;
                    lblTipoVacuna.Visible = esVacuna;

                    if (esVacuna) CargarTiposVacuna();
                }
            }
            else
            {
                cmbTipoVacuna.Visible = false;
                lblTipoVacuna.Visible = false;
            }
        }

        private void LimpiarDatosCliente()
        {
            txtCedula.Clear();
            txtNombreCliente.Clear();
            txtApellidoCliente.Clear();
        }

        private void LimpiarFormulario()
        {
            cargandoDatos = true;
            idCitaSeleccionada = 0;

            LimpiarDatosCliente();
            cmbCliente.SelectedIndex = -1;
            cmbServicio.SelectedIndex = -1;
            cmbEstado.SelectedIndex = 0;

            dtpFechaCita.Value = DateTime.Now;
            dtpHoraCita.Value = DateTime.Now;
            txtObservaciones.Clear();

            cmbTipoVacuna.Visible = false;
            lblTipoVacuna.Visible = false;
            cmbTipoVacuna.Items.Clear();

            // Limpiar DataTables de mascotas
            mascotasDisponibles.Rows.Clear();
            mascotasAsignadas.Rows.Clear();

            // Actualizar DataGridViews
            dgvMascotasDisponibles.DataSource = null;
            dgvMascotasAsignadas.DataSource = null;

            cargandoDatos = false;
        }

        private void HabilitarEventos(bool habilitar)
        {
            eventosHabilitados = habilitar;
        }

        private void btnAgendar_Click(object sender, EventArgs e)
        {
            if (ValidarDatos())
            {
                try
                {
                    int idCliente = Convert.ToInt32(cmbCliente.SelectedValue);
                    int idServicio = Convert.ToInt32(cmbServicio.SelectedValue);
                    DateTime fechaHora = dtpFechaCita.Value.Date + dtpHoraCita.Value.TimeOfDay;

                    string observaciones = txtObservaciones.Text.Trim();
                    if (cmbTipoVacuna.Visible && cmbTipoVacuna.SelectedItem != null)
                    {
                        observaciones = $"Tipo de vacuna: {cmbTipoVacuna.SelectedItem}. " + observaciones;
                    }

                    string idsMascotas = "";
                    foreach (DataGridViewRow row in dgvMascotasAsignadas.Rows)
                    {
                        // Ignorar filas nuevas o sin datos
                        if (row.IsNewRow) continue;

                        if (!string.IsNullOrEmpty(idsMascotas)) idsMascotas += ",";
                        idsMascotas += row.Cells["ID_MASCOTA"].Value.ToString();
                    }

                    // Crear la cita con las mascotas asignadas
                    objCita.IdCliente = idCliente;
                    objCita.IdServicio = idServicio;
                    objCita.FechaHora = fechaHora;
                    objCita.Observaciones = observaciones;
                    objCita.IdsMascotas = idsMascotas;

                    int idCita = objCita.AgendarCita();

                    if (idCita > 0)
                    {
                        MessageBox.Show($"Cita agendada correctamente con ID: {idCita}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        CargarTodasLasCitas();
                        LimpiarFormulario();
                    }
                    else if (idCita == -1)
                    {
                        MessageBox.Show("No se pudo agendar la cita (horario no disponible)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("No se pudo agendar la cita", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al agendar cita: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidarDatos()
        {
            if (cmbCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cliente", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCliente.Focus();
                return false;
            }

            if (cmbServicio.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un servicio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbServicio.Focus();
                return false;
            }

            if (dtpFechaCita.Value < DateTime.Now.Date)
            {
                MessageBox.Show("La fecha y hora de la cita no puede ser en el pasado", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaCita.Focus();
                return false;
            }

            if (cmbTipoVacuna.Visible && cmbTipoVacuna.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el tipo de vacuna", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipoVacuna.Focus();
                return false;
            }

            if (idCitaSeleccionada == 0)
            {
                if (dgvMascotasAsignadas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione al menos una mascota para la cita", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            else
            {
                if (mascotasAsignadas.Rows.Count == 0)
                {
                    MessageBox.Show("Debe haber al menos una mascota asignada a la cita", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (idCitaSeleccionada > 0)
            {
                string estadoActual = "";
                // Obtener el estado actual de la cita seleccionada
                foreach (DataGridViewRow row in dgvCitas.Rows)
                {
                    if (Convert.ToInt32(row.Cells["ID_CITA"].Value) == idCitaSeleccionada)
                    {
                        estadoActual = row.Cells["ESTADO"].Value.ToString();
                        break;
                    }
                }

                if (estadoActual == "CANCELADA")
                {
                    MessageBox.Show("La cita ya está cancelada", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string motivo = Microsoft.VisualBasic.Interaction.InputBox(
                    "Ingrese el motivo de cancelación:",
                    "Cancelar Cita",
                    "Motivo de cancelación"
                ).Trim();

                if (string.IsNullOrWhiteSpace(motivo) || motivo.Equals("Motivo de cancelación", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Debe ingresar un motivo válido para cancelar la cita.", "Cancelación abortada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (objCita.CancelarCita(idCitaSeleccionada, motivo))
                {
                    MessageBox.Show("Cita cancelada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarTodasLasCitas();
                }
                else
                {
                    MessageBox.Show("Cita cancelada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarTodasLasCitas();
                }
            }
            else
            {
                MessageBox.Show("Seleccione una cita para cancelar", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idCitaSeleccionada > 0 && ValidarDatos())
            {
                try
                {
                    objCita.Id = idCitaSeleccionada;
                    objCita.IdCliente = Convert.ToInt32(cmbCliente.SelectedValue);
                    objCita.IdServicio = Convert.ToInt32(cmbServicio.SelectedValue);
                    objCita.FechaHora = dtpFechaCita.Value.Date + dtpHoraCita.Value.TimeOfDay;
                    objCita.Estado = cmbEstado.Text;
                    objCita.Observaciones = txtObservaciones.Text.Trim();

                    // Obtener IDs de mascotas asignadas
                    string idsMascotas = string.Join(",",
                        mascotasAsignadas.AsEnumerable()
                            .Select(row => row.Field<int>("ID_MASCOTA")));

                    objCita.IdsMascotas = idsMascotas;

                    if (objCita.ActualizarCitaCompleta())
                    {
                        MessageBox.Show("Cita actualizada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarTodasLasCitas();
                        LimpiarFormulario();
                    }
                    else
                    {
                        MessageBox.Show("Error al actualizar la cita", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        CargarTodasLasCitas();
                        LimpiarFormulario();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al actualizar cita: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DataTable dtCitas = objCita.ObtenerCitasPorFecha(dtpBuscarFecha.Value.Date);
            dgvCitas.DataSource = dtCitas;
            ConfigurarGridCitas();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            CargarTodasLasCitas();
        }

        private void btnAsignarMascotas_Click(object sender, EventArgs e)
        {
            if (dgvMascotasDisponibles.SelectedRows.Count == 0) return;

            // Obtener IDs de mascotas ya asignadas
            var mascotasAsignadasIds = mascotasAsignadas.AsEnumerable()
                .Select(r => r.Field<int>("ID_MASCOTA"))
                .ToList();

            // Mover de disponibles a asignadas
            foreach (DataGridViewRow fila in dgvMascotasDisponibles.SelectedRows)
            {
                int idMascota = Convert.ToInt32(fila.Cells["ID_MASCOTA"].Value);

                // Validar si la mascota ya está asignada
                if (mascotasAsignadasIds.Contains(idMascota))
                {
                    MessageBox.Show($"La mascota {fila.Cells["NOMBRE"].Value} ya está asignada a esta cita.",
                                  "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    continue;
                }

                string nombre = fila.Cells["NOMBRE"].Value.ToString();
                string especie = fila.Cells["ESPECIE"].Value.ToString();
                string raza = fila.Cells["RAZA"].Value.ToString();

                // Agregar a asignadas
                mascotasAsignadas.Rows.Add(
                    null, // ID_MASCOTA_CITA (se asignará al guardar)
                    idMascota,
                    nombre,
                    especie,
                    raza
                );

                // Eliminar de disponibles
                mascotasDisponibles.Rows.RemoveAt(fila.Index);
            }

            // Actualizar DataGridViews
            dgvMascotasDisponibles.Refresh();
            dgvMascotasAsignadas.Refresh();
        }

        private void btnQuitarMascota_Click(object sender, EventArgs e)
        {
            if (dgvMascotasAsignadas.SelectedRows.Count == 0) return;

            // Obtener filas seleccionadas
            var filasSeleccionadas = dgvMascotasAsignadas.SelectedRows
                .Cast<DataGridViewRow>()
                .ToList();

            // Verificar si se eliminarán todas las mascotas
            bool eliminarTodas = filasSeleccionadas.Count == dgvMascotasAsignadas.Rows
                .Cast<DataGridViewRow>()
                .Count(r => !r.IsNewRow);

            if (eliminarTodas)
            {
                var resultado = MessageBox.Show("Si elimina todas las mascotas de esta cita, la cita se borrará automáticamente. ¿Desea continuar?",
                                              "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado != DialogResult.Yes)
                    return;
            }

            // Mover de asignadas a disponibles
            foreach (var fila in filasSeleccionadas)
            {
                int idMascota = Convert.ToInt32(fila.Cells["ID_MASCOTA"].Value);
                string nombre = fila.Cells["NOMBRE"].Value.ToString();
                string especie = fila.Cells["ESPECIE"].Value.ToString();
                string raza = fila.Cells["RAZA"].Value.ToString();

                // Agregar a disponibles
                mascotasDisponibles.Rows.Add(
                    idMascota,
                    nombre,
                    especie,
                    raza
                );

                // Eliminar de asignadas
                mascotasAsignadas.Rows.RemoveAt(fila.Index);
            }

            // Actualizar DataGridViews
            dgvMascotasDisponibles.Refresh();
            dgvMascotasAsignadas.Refresh();

            // Si se eliminaron todas, cancelar la cita (verificar directamente en el DataTable)
            if (mascotasAsignadas.Rows.Count == 0)
            {
                if (objCita.EliminarCitaCompleta(idCitaSeleccionada))
                {
                    MessageBox.Show("La cita ha sido eliminada al no tener mascotas asignadas.",
                                  "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarTodasLasCitas();
                }
                else
                {
                    MessageBox.Show("La cita ha sido eliminada al no tener mascotas asignadas.",
              "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarTodasLasCitas();
                }
            }
        }

        private void btnCalendarioCitas_Click(object sender, EventArgs e)
        {
            frmCalendarioCitasMedicas calendario = new frmCalendarioCitasMedicas(nombreUsuario, idUsuario);
            calendario.MdiParent = this.MdiParent;
            calendario.Show();
        }

        private void dgvCitas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // e.RowIndex = -1 si se hace click en encabezado
            if (e.RowIndex < 0) return;
            RellenarFormularioDesdeFila(dgvCitas.Rows[e.RowIndex]);
        }

        private void RellenarFormularioDesdeFila(DataGridViewRow row)
        {
            cargandoDatos = true;
            idCitaSeleccionada = Convert.ToInt32(row.Cells["ID_CITA"].Value);
            int idCliente = Convert.ToInt32(row.Cells["ID_CLIENTE"].Value);

            // Cliente
            cmbCliente.SelectedValue = idCliente;
            var dtCliente = objCliente.ObtenerClientePorId(idCliente);
            if (dtCliente.Rows.Count > 0)
            {
                txtCedula.Text = dtCliente.Rows[0]["CEDULA"].ToString();
                txtNombreCliente.Text = dtCliente.Rows[0]["NOMBRE"].ToString();
                txtApellidoCliente.Text = dtCliente.Rows[0]["APELLIDO"].ToString();
            }

            // Servicio
            cmbServicio.SelectedValue = row.Cells["ID_SERVICIO"].Value;

            // Fecha y hora
            var fechaHora = (DateTime)row.Cells["FECHA_HORA"].Value;
            dtpFechaCita.Value = fechaHora.Date;
            dtpHoraCita.Value = DateTime.Today.Add(fechaHora.TimeOfDay);

            // Observaciones y estado
            txtObservaciones.Text = row.Cells["OBSERVACIONES"].Value?.ToString();
            cmbEstado.SelectedItem = row.Cells["ESTADO"].Value?.ToString();

            // Mascotas
            CargarMascotasAsignadas(idCitaSeleccionada);
            CargarMascotasDisponibles(idCliente);

            cargandoDatos = false;
        }

        private void dgvCitas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //ccc
        }
    }
}