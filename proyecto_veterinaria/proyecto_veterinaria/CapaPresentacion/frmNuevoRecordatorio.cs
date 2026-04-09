using CapaNegocio;
using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmNuevoRecordatorio : Form
    {
        private CL_Recordatorio objRecordatorio = new CL_Recordatorio();

        public string CorreoUsuario { get; private set; }
        public int? IdCita { get; private set; }
        public int? IdVacuna { get; private set; }
        public string Tipo { get; private set; }
        public string Mensaje { get; private set; }
        public string Anticipacion { get; private set; }

        public frmNuevoRecordatorio()
        {
            InitializeComponent();
            CargarCombos();

            cmbTipo.Items.AddRange(new string[] { "CITA", "VACUNA" });
            cmbTipo.SelectedIndex = 0; 
            cmbCita.Enabled = true;
            cmbVacuna.Enabled = false;
        }

        private void CargarCombos()
        {
            try
            {
                DataTable dtUsuarios = objRecordatorio.ObtenerCorreosUsuarios();
                cmbCorreoUsuario.DataSource = dtUsuarios;
                cmbCorreoUsuario.DisplayMember = "CORREO_ELECTRONICO";
                cmbCorreoUsuario.ValueMember = "ID_USUARIO";
                cmbCorreoUsuario.SelectedIndex = -1;

                // Cargar citas pendientes
                DataTable dtCitas = objRecordatorio.ObtenerCitasPendientes();
                foreach (DataRow row in dtCitas.Rows)
                {
                    DateTime fecha = Convert.ToDateTime(row["FECHA_HORA"]);
                    row["DISPLAY_TEXT"] = $"{row["NOMBRE_SERVICIO"]} - {fecha:dd/MM/yyyy HH:mm} - {row["MASCOTA"]}";
                }
                cmbCita.DataSource = dtCitas;
                cmbCita.DisplayMember = "DISPLAY_TEXT";
                cmbCita.ValueMember = "ID_CITA";
                cmbCita.SelectedIndex = -1;

                // Cargar vacunas próximas 
                DataTable dtVacunas = objRecordatorio.ObtenerVacunasProximas();
                foreach (DataRow row in dtVacunas.Rows)
                {
                    DateTime fecha = Convert.ToDateTime(row["FECHA_PROXIMA"]);
                    row["DISPLAY_TEXT"] = $"{row["TIPO_VACUNA"]} - {fecha:dd/MM/yyyy} - {row["MASCOTA"]}";
                }
                cmbVacuna.DataSource = dtVacunas;
                cmbVacuna.DisplayMember = "DISPLAY_TEXT";
                cmbVacuna.ValueMember = "ID_VACUNA";
                cmbVacuna.SelectedIndex = -1;

                // Cargar tipos de anticipación
                cmbAnticipacion.Items.AddRange(new string[] {
                    "15_DIAS", "7_DIAS", "1_MES", "12_HORAS",
                    "10_HORAS", "5_MINUTOS", "30_SEGUNDOS"
                });
                cmbAnticipacion.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esCita = cmbTipo.SelectedItem?.ToString() == "CITA";
            cmbCita.Enabled = esCita;
            cmbVacuna.Enabled = !esCita;

            txtMensaje.Clear();

            if (esCita)
            {
                cmbVacuna.SelectedIndex = -1;
            }
            else
            {
                cmbCita.SelectedIndex = -1;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMensaje.Text))
            {
                MessageBox.Show("El mensaje es requerido", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbTipo.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un tipo", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Tipo = cmbTipo.SelectedItem.ToString();
            Mensaje = txtMensaje.Text;
            Anticipacion = cmbAnticipacion.SelectedItem?.ToString();

            CorreoUsuario = cmbCorreoUsuario.SelectedValue != null ?
                cmbCorreoUsuario.Text : null;

            if (Tipo == "CITA")
            {
                IdCita = cmbCita.SelectedValue != null ?
                    (int?)Convert.ToInt32(cmbCita.SelectedValue) : null;
                IdVacuna = null;
            }
            else
            {
                IdVacuna = cmbVacuna.SelectedValue != null ?
                    (int?)Convert.ToInt32(cmbVacuna.SelectedValue) : null;
                IdCita = null;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        private string GenerarMensajeRecordatorio()
        {
            StringBuilder mensaje = new StringBuilder();

            if (cmbTipo.SelectedItem?.ToString() == "CITA" && cmbCita.SelectedItem != null)
            {
                DataRowView citaSeleccionada = (DataRowView)cmbCita.SelectedItem;
                string anticipacion = cmbAnticipacion.SelectedItem?.ToString() ?? "1_MES";

                mensaje.AppendLine("Recordatorio de CITA");
                mensaje.AppendLine();
                mensaje.AppendLine($"Tiene una cita pendiente dentro de {anticipacion}.");

                DateTime fechaHora = Convert.ToDateTime(citaSeleccionada["FECHA_HORA"]);
                string fechaFormateada = fechaHora.ToString("dd/MM/yyyy HH:mm");

                mensaje.AppendLine($"Detalles: {fechaFormateada} - Servicio: {citaSeleccionada["NOMBRE_SERVICIO"]}.");

                string cedulaCliente = citaSeleccionada.Row.Table.Columns.Contains("CEDULA_CLIENTE")
                    ? citaSeleccionada["CEDULA_CLIENTE"].ToString()
                    : "No disponible";

                mensaje.AppendLine($"Cliente: {citaSeleccionada["CLIENTE"]} ({cedulaCliente}).");
                mensaje.AppendLine($"Mascota: {citaSeleccionada["MASCOTA"]}.");

                var veterinarios = ObtenerVeterinariosParaCita(Convert.ToInt32(citaSeleccionada["ID_CITA"]));
                if (veterinarios.Count > 0)
                {
                    mensaje.AppendLine($"Veterinario(s): {string.Join(", ", veterinarios)}.");
                }

                if (!string.IsNullOrEmpty(citaSeleccionada["OBSERVACIONES"].ToString()))
                {
                    mensaje.AppendLine($"Observaciones: {citaSeleccionada["OBSERVACIONES"]}");
                }
            }
            else if (cmbTipo.SelectedItem?.ToString() == "VACUNA" && cmbVacuna.SelectedItem != null)
            {
                DataRowView vacunaSeleccionada = (DataRowView)cmbVacuna.SelectedItem;
                string anticipacion = cmbAnticipacion.SelectedItem?.ToString() ?? "1_MES";

                mensaje.AppendLine("Recordatorio de VACUNA");
                mensaje.AppendLine();
                mensaje.AppendLine($"Vacunación próxima dentro de {anticipacion}.");

                DateTime fechaProxima = Convert.ToDateTime(vacunaSeleccionada["FECHA_PROXIMA"]);
                string fechaFormateada = fechaProxima.ToString("dd/MM/yyyy");

                mensaje.AppendLine($"Detalles: {fechaFormateada} - Vacuna: {vacunaSeleccionada["TIPO_VACUNA"]}.");

                string cedulaCliente = vacunaSeleccionada.Row.Table.Columns.Contains("CEDULA_CLIENTE")
                    ? vacunaSeleccionada["CEDULA_CLIENTE"].ToString()
                    : "No disponible";

                mensaje.AppendLine($"Cliente: {vacunaSeleccionada["CLIENTE"]} ({cedulaCliente}).");
                mensaje.AppendLine($"Mascota: {vacunaSeleccionada["MASCOTA"]}.");
                mensaje.AppendLine($"Descripción: {vacunaSeleccionada["DESCRIPCION"]}.");

                if (vacunaSeleccionada["FECHA_APLICACION"] != DBNull.Value)
                {
                    DateTime fechaAplicacion = Convert.ToDateTime(vacunaSeleccionada["FECHA_APLICACION"]);
                    string fechaAplicacionFormateada = fechaAplicacion.ToString("dd/MM/yyyy");
                    mensaje.AppendLine($"Última aplicación: {fechaAplicacionFormateada}.");
                }
            }

            return mensaje.ToString();
        }
        private List<string> ObtenerVeterinariosParaCita(int idCita)
        {
            List<string> veterinarios = new List<string>();

            try
            {
                CL_Cita objCita = new CL_Cita();
                DataTable dtCita = objCita.ObtenerCitaCompleta(idCita);

                if (dtCita.Rows.Count > 0)
                {
                    int idServicio = Convert.ToInt32(dtCita.Rows[0]["ID_SERVICIO"]);

                    CL_Veterinario objVeterinario = new CL_Veterinario();
                    DataTable dtVeterinarios = objVeterinario.ObtenerVeterinariosPorServicio(idServicio);

                    foreach (DataRow row in dtVeterinarios.Rows)
                    {
                        veterinarios.Add($"{row["NOMBRE"]} {row["APELLIDO"]}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener veterinarios: {ex.Message}");
            }

            return veterinarios;
        }
        private void btnGenerarMensaje_Click(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedItem == null ||
                (cmbTipo.SelectedItem.ToString() == "CITA" && cmbCita.SelectedItem == null) ||
                (cmbTipo.SelectedItem.ToString() == "VACUNA" && cmbVacuna.SelectedItem == null))
            {
                MessageBox.Show("Por favor seleccione todos los campos requeridos", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtMensaje.Text = GenerarMensajeRecordatorio();
        }

        private void frmNuevoRecordatorio_Load(object sender, EventArgs e)
        {
            cmbCita.SelectedIndexChanged += cmbCita_SelectedIndexChanged;
            cmbVacuna.SelectedIndexChanged += cmbVacuna_SelectedIndexChanged;
        }
        private void cmbCita_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCita.SelectedIndex >= 0)
            {
                txtMensaje.Text = GenerarMensajeRecordatorio();
            }
        }

        private void cmbVacuna_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbVacuna.SelectedIndex >= 0)
            {
                txtMensaje.Text = GenerarMensajeRecordatorio();
            }
        }

    }
}