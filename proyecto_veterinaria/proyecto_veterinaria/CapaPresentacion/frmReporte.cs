using CapaDatos.Interface;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace proyecto_veterinaria.CapaPresentacion
{
    public partial class frmReporte : Form
    {
        private CL_Recordatorio objRecordatorio = new CL_Recordatorio();
        private int idUsuarioActual; 

        public frmReporte(int idUsuario)
        {
            InitializeComponent();
            idUsuarioActual = idUsuario;
        }

        private void frmReporte_Load(object sender, EventArgs e)
        {
            // Establecer fechas por defecto (últimos 30 días)
            dtpFechaInicio.Value = DateTime.Now.AddDays(-30);
            dtpFechaFin.Value = DateTime.Now;

            ConfigurarDataGridView();
            CargarReportes();
            CargarConfiguraciones();
        }

        private void ConfigurarDataGridView()
        {
            dgvReportes.Columns.Clear();

            dgvReportes.Columns.Add("ID_RECORDATORIO", "ID");
            dgvReportes.Columns.Add("ID_USUARIO", "ID Usuario");
            dgvReportes.Columns.Add("ID_CITA", "ID Cita");
            dgvReportes.Columns.Add("ID_VACUNA", "ID Vacuna");
            dgvReportes.Columns.Add("TIPO", "Tipo");
            dgvReportes.Columns.Add("MENSAJE", "Mensaje");
            dgvReportes.Columns.Add("FECHA_ENVIO", "Fecha Envío");
            dgvReportes.Columns.Add("LEIDO", "Leído");
            dgvReportes.Columns.Add("CONTADOR", "Veces Mostrado");

            // Ajustar ancho de columnas
            dgvReportes.Columns["ID_RECORDATORIO"].Width = 50;
            dgvReportes.Columns["ID_USUARIO"].Width = 70;
            dgvReportes.Columns["ID_CITA"].Width = 60;
            dgvReportes.Columns["ID_VACUNA"].Width = 70;
            dgvReportes.Columns["TIPO"].Width = 80;
            dgvReportes.Columns["FECHA_ENVIO"].Width = 120;
            dgvReportes.Columns["LEIDO"].Width = 60;
            dgvReportes.Columns["CONTADOR"].Width = 80;

            dgvReportes.Columns["MENSAJE"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void CargarReportes()
        {
            try
            {
                DateTime fechaInicio = dtpFechaInicio.Value.Date;
                DateTime fechaFin = dtpFechaFin.Value.Date.AddDays(1).AddSeconds(-1);

                if (fechaInicio > fechaFin)
                {
                    MessageBox.Show("La fecha inicial no puede ser mayor que la fecha final", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataTable dtRecordatorios = objRecordatorio.ObtenerTodosRecordatorios(fechaInicio, fechaFin);

                dgvReportes.Rows.Clear();

                foreach (DataRow row in dtRecordatorios.Rows)
                {
                    dgvReportes.Rows.Add(
                        row["ID_RECORDATORIO"],
                        row["ID_USUARIO"] != DBNull.Value ? row["ID_USUARIO"] : null,
                        row["ID_CITA"] != DBNull.Value ? row["ID_CITA"] : null,
                        row["ID_VACUNA"] != DBNull.Value ? row["ID_VACUNA"] : null,
                        row["TIPO"],
                        row["MENSAJE"],
                        Convert.ToDateTime(row["FECHA_ENVIO"]).ToString("g"),
                        Convert.ToBoolean(row["LEIDO"]) ? "Sí" : "No",
                        row["CONTADOR_MOSTRADO"]
                    );
                }

                lblTitulo.Text = $"Reporte de Recordatorios ({dgvReportes.Rows.Count} registros)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los reportes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarConfiguraciones()
        {
            try
            {
                DataTable dtConfig = objRecordatorio.ObtenerConfiguracionesRecordatorios();
                dgvConfiguraciones.DataSource = dtConfig;

                // Configurar columnas del DataGridView de configuraciones
                dgvConfiguraciones.Columns["ID_CONFIG"].HeaderText = "ID";
                dgvConfiguraciones.Columns["TIPO_RECORDATORIO"].HeaderText = "Tipo";
                dgvConfiguraciones.Columns["ANTICIPACION"].HeaderText = "Anticipación";
                dgvConfiguraciones.Columns["MENSAJE"].HeaderText = "Mensaje";
                dgvConfiguraciones.Columns["ACTIVO"].HeaderText = "Activo";

                dgvConfiguraciones.Columns["MENSAJE"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar configuraciones: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            CargarReportes();
        }

        private void btnNuevoRecordatorio_Click(object sender, EventArgs e)
        {
            using (var form = new frmNuevoRecordatorio())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        int idRecordatorio = objRecordatorio.RegistrarRecordatorio(
                            form.CorreoUsuario,
                            form.IdCita,
                            form.IdVacuna,
                            form.Tipo,
                            form.Mensaje,
                            form.Anticipacion
                        );

                        if (idRecordatorio > 0)
                        {
                            MessageBox.Show("Recordatorio registrado correctamente", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarReportes();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al registrar recordatorio: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEditarRecordatorio_Click(object sender, EventArgs e)
        {
            if (dgvReportes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un recordatorio para editar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idRecordatorio = Convert.ToInt32(dgvReportes.SelectedRows[0].Cells["ID_RECORDATORIO"].Value);
            string mensajeActual = dgvReportes.SelectedRows[0].Cells["MENSAJE"].Value.ToString();
            bool leido = dgvReportes.SelectedRows[0].Cells["LEIDO"].Value.ToString() == "Sí";

            using (var form = new frmEditarRecordatorio(idRecordatorio, mensajeActual, leido))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        bool resultado = objRecordatorio.ActualizarRecordatorio(
                            idRecordatorio,
                            form.Mensaje,
                            form.Leido
                        );

                        if (resultado)
                        {
                            MessageBox.Show("Recordatorio actualizado correctamente", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarReportes();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al actualizar recordatorio: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEliminarRecordatorio_Click(object sender, EventArgs e)
        {
            if (dgvReportes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un recordatorio para eliminar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idRecordatorio = Convert.ToInt32(dgvReportes.SelectedRows[0].Cells["ID_RECORDATORIO"].Value);

            if (MessageBox.Show("¿Está seguro que desea eliminar este recordatorio?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    bool resultado = objRecordatorio.EliminarRecordatorio(idRecordatorio);

                    if (resultado)
                    {
                        MessageBox.Show("Recordatorio eliminado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarReportes();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar recordatorio: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnActualizarConfig_Click(object sender, EventArgs e)
        {
            if (dgvConfiguraciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una configuración para actualizar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvConfiguraciones.SelectedRows[0];
            int idConfig = Convert.ToInt32(row.Cells["ID_CONFIG"].Value);
            string mensaje = row.Cells["MENSAJE"].Value.ToString();
            bool activo = Convert.ToBoolean(row.Cells["ACTIVO"].Value);

            try
            {
                bool resultado = objRecordatorio.ActualizarConfiguracionRecordatorio(
                    idConfig,
                    mensaje,
                    activo
                );

                if (resultado)
                {
                    MessageBox.Show("Configuración actualizada correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarConfiguraciones();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar configuración: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerarRecordatorios_Click(object sender, EventArgs e)
        {
            try
            {
                objRecordatorio.GenerarRecordatoriosPendientes(idUsuarioActual);
                MessageBox.Show("Recordatorios generados correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarReportes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar recordatorios: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}