using System;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class frmNotificacion : Form
    {
        private System.Windows.Forms.Timer autoCloseTimer;
        private CL_Recordatorio recordatorio;
        private bool marcarComoLeido = true;

        public frmNotificacion(CL_Recordatorio recordatorio, bool marcarComoLeido = true)
        {
            InitializeComponent();
            this.recordatorio = recordatorio;
            this.marcarComoLeido = marcarComoLeido;
            ConfigurarInterfaz(recordatorio);
        }

        private void ConfigurarInterfaz(CL_Recordatorio recordatorio)
        {
            this.Text = $"Recordatorio de {recordatorio.Tipo}";

            // Configuración del tamaño y diseño
            this.Size = new Size(600, 350); 
            lblMensaje.AutoSize = false;
            lblMensaje.MaximumSize = new Size(560, 200);
            lblMensaje.TextAlign = ContentAlignment.TopLeft;
            lblMensaje.Font = new Font("Segoe UI", 10);

            // Configurar detalles adicionales
            lblDetalles.AutoSize = false;
            lblDetalles.MaximumSize = new Size(560, 150);
            lblDetalles.TextAlign = ContentAlignment.TopLeft;
            lblDetalles.Font = new Font("Segoe UI", 9);

            if (recordatorio.Tipo == "CITA")
            {
                this.BackColor = Color.LightBlue;
                lblMensaje.Text = "Recordatorio de Cita:\n" + recordatorio.Mensaje;
                if (recordatorio.IdCita.HasValue)
                {
                    var detallesCita = ObtenerDetallesCita(recordatorio.IdCita.Value);
                    lblDetalles.Text = detallesCita;
                }

            }
            else if (recordatorio.Tipo == "VACUNA")
            {
                this.BackColor = Color.LightGreen;
                lblMensaje.Text = "Recordatorio de Vacunación:\n" + recordatorio.Mensaje;

                if (recordatorio.IdVacuna.HasValue)
                {
                    var detallesVacuna = ObtenerDetallesVacuna(recordatorio.IdVacuna.Value);
                    lblDetalles.Text = detallesVacuna;
                }
            }

            autoCloseTimer = new System.Windows.Forms.Timer();
            autoCloseTimer.Interval = 10000; // 10 segundos
            autoCloseTimer.Tick += (s, e) =>
            {
                autoCloseTimer.Stop();
                this.DialogResult = DialogResult.OK;
                this.Close();
            };
            autoCloseTimer.Start();
        }

        private string ObtenerDetallesCita(int idCita)
        {

            try
            {
                var atencionMedica = new CL_AtencionMedica();
                var dt = atencionMedica.ObtenerDetallesAtencionMedica(idCita);

                if (dt.Rows.Count > 0)
                {
                    return $" Servicio: {dt.Rows[0]["NOMBRE_SERVICIO"]}\n" +
                           $"Veterinario: {dt.Rows[0]["NOMBRE_VETERINARIO"]}\n" +
                           $" Observaciones: {dt.Rows[0]["OBSERVACIONES"]}";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalles de cita: {ex.Message}");
            }

            return "Información adicional no disponible";
        }
        private string ObtenerDetallesVacuna(int idVacuna)
        {
            try
            {
                var atencionMedica = new CL_Recordatorio();
                var dt = atencionMedica.ObtenerVacunasAplicadas(idVacuna);

                if (dt.Rows.Count > 0)
                {
                    return $" Mascota: {dt.Rows[0]["NOMBRE_MASCOTA"]}\n" +
                           $" Vacuna: {dt.Rows[0]["NOMBRE_VACUNA"]}\n" +
                           $"Fecha aplicación: {Convert.ToDateTime(dt.Rows[0]["FECHA_APLICACION"]):dd/MM/yyyy}\n" +
                           $" Próxima dosis: {Convert.ToDateTime(dt.Rows[0]["FECHA_PROXIMA"]):dd/MM/yyyy}\n" +
                           $" Descripción: {dt.Rows[0]["DESCRIPCION"]}";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalles de vacuna: {ex.Message}");
            }

            return "Información adicional no disponible";
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            autoCloseTimer?.Stop();

            if (marcarComoLeido)
            {
                try
                {
                    CL_Recordatorio objRecordatorio = new CL_Recordatorio();
                    objRecordatorio.MarcarComoLeido(recordatorio.Id);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al marcar como leído: {ex.Message}");
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}