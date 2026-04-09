using CapaNegocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class frmCalendarioCitasMedicas : Form
    {
        private CL_Cita objCita = new CL_Cita();
        private CL_Recordatorio objRecordatorio = new CL_Recordatorio();
        private RecordatorioTimer recordatorioTimer;
        private System.Windows.Forms.Timer timerRecordatorios;
        private string nombreUsuario;
        private int idUsuario;

        public frmCalendarioCitasMedicas(string nombreUsuario, int idUsuario)
        {
            InitializeComponent();
            this.nombreUsuario = nombreUsuario;
            this.idUsuario = idUsuario;
            ConfigurarCalendario();
            ConfigurarTimerRecordatorios();
            CargarCitasMes(monthCalendar1.SelectionStart);
            this.Load += frmCalendarioCitasMedicas_Load;
        }

        private void ConfigurarCalendario()
        {
            monthCalendar1.TitleBackColor = Color.SteelBlue;
            monthCalendar1.TitleForeColor = Color.White;
            monthCalendar1.TrailingForeColor = Color.Gray;
            monthCalendar1.ShowTodayCircle = true;
            monthCalendar1.CalendarDimensions = new Size(2, 1);
            monthCalendar1.MaxSelectionCount = 1;
        }

        private void ConfigurarTimerRecordatorios()
        {
            timerRecordatorios = new System.Windows.Forms.Timer();
            timerRecordatorios.Interval = 30000; // 30 segundos
            timerRecordatorios.Tick += async (sender, e) => await VerificarRecordatorios(); timerRecordatorios.Start();
            timerRecordatorios.Start();

        }
        private void InicializarTimerRecordatorios()
        {
            recordatorioTimer = new RecordatorioTimer(VerificarRecordatorios);
            recordatorioTimer.Start();
        }
        private void TimerRecordatorios_Tick(object sender, EventArgs e)
        {
            VerificarRecordatorios();
        }

        private async Task VerificarRecordatorios()
        {
            try
            {
                var recordatorios = objRecordatorio.ObtenerRecordatoriosPendientes(idUsuario);

                foreach (var recordatorio in recordatorios)
                {
                    MostrarNotificacion(recordatorio);
                    objRecordatorio.MarcarComoLeido(recordatorio.Id);

                    // Actualizar la vista si es una cita relacionada con este calendario
                    if (recordatorio.IdCita.HasValue)
                    {
                        ActualizarVistaCita(recordatorio.IdCita.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar recordatorios: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarNotificacion(CL_Recordatorio recordatorio)
        {
            //MessageBox.Show(recordatorio.Mensaje, $"Recordatorio de {recordatorio.Tipo}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            frmNotificacion notificacion = new frmNotificacion(recordatorio);
            notificacion.ShowDialog();
        }

        private void CargarCitasMes(DateTime fecha)
        {
            try
            {
                DateTime primerDiaMes = new DateTime(fecha.Year, fecha.Month, 1);
                DateTime ultimoDiaMes = primerDiaMes.AddMonths(1).AddDays(-1);

                DataTable dtCitas = objCita.ObtenerCitasPorRangoFechas(primerDiaMes, ultimoDiaMes);
                ResaltarDiasConCitas(dtCitas);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar citas del mes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResaltarDiasConCitas(DataTable dtCitas)
        {
            monthCalendar1.RemoveAllBoldedDates();

            if (dtCitas != null && dtCitas.Rows.Count > 0)
            {
                foreach (DataRow row in dtCitas.Rows)
                {
                    DateTime fechaCita = Convert.ToDateTime(row["FECHA_HORA"]);
                    monthCalendar1.AddBoldedDate(fechaCita.Date);
                }
                monthCalendar1.UpdateBoldedDates();
            }
        }

        private void CargarCitasDia(DateTime fecha)
        {
            try
            {
                DataTable dtCitas = objCita.ObtenerCitasPorFecha(fecha.Date);
                MostrarCitasEnDataGridView(dtCitas);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar citas del día: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarCitasEnDataGridView(DataTable dtCitas)
        {
            dataGridViewCitas.DataSource = dtCitas;

            if (dtCitas != null && dtCitas.Rows.Count > 0)
            {
                ConfigurarColumnasDataGridView();
            }
        }

        private void ConfigurarColumnasDataGridView()
        {
            dataGridViewCitas.Columns["ID_CITA"].HeaderText = "ID";
            dataGridViewCitas.Columns["NOMBRE_CLIENTE"].HeaderText = "Cliente";
            dataGridViewCitas.Columns["NOMBRE_MASCOTA"].HeaderText = "Mascota";
            dataGridViewCitas.Columns["NOMBRE_SERVICIO"].HeaderText = "Servicio";
            dataGridViewCitas.Columns["FECHA_HORA"].HeaderText = "Fecha y Hora";
            dataGridViewCitas.Columns["ESTADO"].HeaderText = "Estado";

            dataGridViewCitas.Columns["ID_CLIENTE"].Visible = false;
            dataGridViewCitas.Columns["ID_MASCOTA"].Visible = false;
            dataGridViewCitas.Columns["ID_SERVICIO"].Visible = false;
            dataGridViewCitas.Columns["ESTADO"].Visible = false;

            dataGridViewCitas.Columns["FECHA_HORA"].DefaultCellStyle.Format = "g";
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            CargarCitasDia(e.Start);
        }

        private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
        {
            CargarCitasDia(e.Start);
        }

        private void dataGridViewCitas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewCitas.Rows[e.RowIndex];
                MostrarDetalleCita(row);
            }
        }

        private void MostrarDetalleCita(DataGridViewRow row)
        {
            string mensaje = $"ID Cita: {row.Cells["ID_CITA"].Value}\n" +
                            $"ID Cliente: {row.Cells["ID_CLIENTE"].Value}\n" +
                            $"Cliente: {row.Cells["NOMBRE_CLIENTE"].Value}\n" +
                            $"ID Mascota: {row.Cells["ID_MASCOTA"].Value}\n" +
                            $"Mascota: {row.Cells["NOMBRE_MASCOTA"].Value}\n" +
                            $"ID Servicio: {row.Cells["ID_SERVICIO"].Value}\n" +
                            $"Servicio: {row.Cells["NOMBRE_SERVICIO"].Value}\n" +
                            $"Fecha y Hora: {Convert.ToDateTime(row.Cells["FECHA_HORA"].Value):g}\n" +
                            $"Estado: {row.Cells["ESTADO"].Value}\n" +
                            $"Observaciones: {row.Cells["OBSERVACIONES"].Value}";

            MessageBox.Show(mensaje, "Detalle de Cita", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHoy_Click(object sender, EventArgs e)
        {
            monthCalendar1.SetDate(DateTime.Today);
            CargarCitasDia(DateTime.Today);
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            monthCalendar1.SelectionStart = monthCalendar1.SelectionStart.AddMonths(-1);
            CargarCitasMes(monthCalendar1.SelectionStart);
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            monthCalendar1.SelectionStart = monthCalendar1.SelectionStart.AddMonths(1);
            CargarCitasMes(monthCalendar1.SelectionStart);
        }

        private void frmCalendarioCitasMedicas_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (timerRecordatorios != null)
            {
                timerRecordatorios.Stop();
                timerRecordatorios.Dispose();
            }
        }
        private void ActualizarVistaCita(int idCita)
        {
            if (dataGridViewCitas.DataSource is DataTable dt)
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (Convert.ToInt32(row["ID_CITA"]) == idCita)
                    {
                        // Resaltar la fila, por ejemplo
                        int index = dt.Rows.IndexOf(row);
                        dataGridViewCitas.Rows[index].Selected = true;
                        dataGridViewCitas.FirstDisplayedScrollingRowIndex = index;
                        break;
                    }
                }
            }
        }

        private async void frmCalendarioCitasMedicas_Load(object sender, EventArgs e)
        {
            await VerificarRecordatorios();
        }
    }
}