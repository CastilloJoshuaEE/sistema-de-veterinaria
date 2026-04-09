using proyecto_veterinaria.CapaPresentacion;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace CapaPresentacion
{
    public partial class FrmSistema : Form
    {
        private string nombreUsuario;
        private int idUsuario;
        private bool isDarkMode = false;
        private Dictionary<string, string> keywords;
        private Dictionary<string, Dictionary<string, string>> translations;
        private CL_Recordatorio objRecordatorio;
        public FrmSistema()
        {
            InitializeComponent();
            InitializeLanguageSupport();
            InitializeKeywords();
            this.IsMdiContainer = true;
            this.DoubleBuffered = true;


            panelMDIContainer.Dock = DockStyle.Fill;
            panelMDIContainer.Visible = true;
        }



        private void InitializeKeywords()
        {
            keywords = new Dictionary<string, string>
            {
                { "clientes", "frmCliente" },
                { "registro de clientes", "frmCliente" },
                { "mascotas", "frmMascota" },
                { "registro de mascotas", "frmMascota" },
                { "citas", "frmCita" },
                { "agendar citas", "frmCita" },
                { "facturas", "frmFactura" },
                { "ver facturas", "frmFactura" },
                { "historial medico", "frmHistorialMedico" },
                { "registrarse", "frmRegistrarme" }
            };
        }

        private void FrmSistema_Load(object sender, EventArgs e)
        {
            pictureBoxLogo.Visible = true;
          
        }

        private void OcultarControlesInicio()
        {
            panelControles.Visible = false;
        }

        private void MostrarControlesInicio()
        {
            panelControles.Visible = true;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string text = searchBox.Text.ToLower();

            if (keywords.ContainsKey(text))
            {
                string formName = keywords[text];
                AbrirFormulario(formName);
                searchBox.Clear();
            }
            else
            {
                var keywordList = string.Join(", ", keywords.Keys);
                MessageBox.Show($"No se encontró su búsqueda. Intente con alguna de las siguientes palabras clave: {keywordList}",
                                "Búsqueda sin resultados",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                searchBox.Clear();
            }
        }
        private void AbrirFormulario(string formName)
        {
            // Cerrar formulario existente si está abierto
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.Name.Equals(formName, StringComparison.OrdinalIgnoreCase))
                {
                    frm.Close();
                    break;
                }
            }

            try
            {
                Form formToOpen = null;

                switch (formName.ToLower())
                {
                    case "frmcliente":
                        formToOpen = new frmCliente(isDarkMode);
                        break;
                    case "frmmascota":
                        formToOpen = new frmMascota();
                        break;
                    case "frmhistorialmedico":
                        formToOpen = new frmHistorialMedico();
                        break;
                    case "frmcita":
                        formToOpen = new frmCita(nombreUsuario, idUsuario);
                        break;
                    case "frmfactura":
                        formToOpen = SeleccionarClienteYMostrarFactura();
                        break;
                    case "frmregistrarme":
                        formToOpen = new frmRegistrarme();
                        break;
                    case "frmveterinario":
                        formToOpen = new frmVeterinario(isDarkMode);
                        break;
                    case "frmservicio":
                        formToOpen = new frmServicio();
                        break;
                    case "frmatencionmedica":
                        formToOpen = new frmAtencionMedica(nombreUsuario, idUsuario);
                        break;
                    case "frmreporte":
                        formToOpen = new frmReporte(idUsuario);
                        break;
                }


                if (formToOpen != null)
                {
                    OcultarControlesInicio();

                    // Configuración MDI
                    formToOpen.MdiParent = this;
                    formToOpen.StartPosition = FormStartPosition.CenterScreen;
                    formToOpen.FormBorderStyle = FormBorderStyle.Sizable;
                    formToOpen.WindowState = FormWindowState.Normal;

                    formToOpen.FormClosed += (s, e) =>
                    {
                        if (this.MdiChildren.Length == 0)
                        {
                            MostrarControlesInicio();
                        }
                    };

                    formToOpen.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir formulario: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private Form SeleccionarClienteYMostrarFactura()
        {
            using (var dialog = new frmSeleccionarCedula())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string cedulaSeleccionada = dialog.CedulaSeleccionada;

                    if (!string.IsNullOrEmpty(cedulaSeleccionada))
                    {
                        try
                        {
                            var facturaForm = new frmFactura(cedulaSeleccionada);
                            facturaForm.MdiParent = this;
                            facturaForm.FormBorderStyle = FormBorderStyle.Sizable;
                            facturaForm.WindowState = FormWindowState.Normal;
                            facturaForm.StartPosition = FormStartPosition.CenterScreen;

                            // ✅ Ocultar Home al abrir frmFactura
                            OcultarControlesInicio();

                            facturaForm.FormClosed += (s, e) =>
                            {
                                if (this.MdiChildren.Length == 0)
                                {
                                    MostrarControlesInicio();
                                }
                            };

                            facturaForm.Show();
                            return facturaForm;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error al abrir facturas: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se seleccionó una cédula válida.", "Advertencia",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            return null;
        }


        private void cERRARSESIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show(
                "¿Estás seguro de que deseas cerrar la sesión?",
                "Cerrar Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                this.Close();
            }
        }


        private void mODOCLAROToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            isDarkMode = false;
            AplicarTema();
        }

        private void mODOOSCUROToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            isDarkMode = true;
            AplicarTema();
        }

        private void AplicarTema()
        {
            this.BackColor = isDarkMode ? Color.FromArgb(45, 45, 48) : Color.White;

            foreach (ToolStripMenuItem menuItem in menuStrip.Items)
            {
                menuItem.ForeColor = isDarkMode ? Color.White : Color.Black;
            }

            foreach (Form frm in this.MdiChildren)
            {
                frm.BackColor = isDarkMode ? Color.FromArgb(45, 45, 48) : Color.White;
                CambiarColoresControles(frm.Controls);
            }

            CambiarColoresControles(this.Controls);
        }

        private void CambiarColoresControles(Control.ControlCollection controles)
        {
            foreach (Control ctrl in controles)
            {
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = isDarkMode ? Color.White : Color.Black;
                }
                else if (ctrl is GroupBox groupBox)
                {
                    groupBox.ForeColor = isDarkMode ? Color.White : Color.Black;
                    CambiarColoresControles(groupBox.Controls);
                }
                else if (ctrl is TextBox textBox)
                {
                    textBox.BackColor = isDarkMode ? Color.FromArgb(30, 30, 30) : Color.White;
                    textBox.ForeColor = isDarkMode ? Color.White : Color.Black;
                }
                else if (ctrl is ComboBox comboBox)
                {
                    comboBox.BackColor = isDarkMode ? Color.FromArgb(30, 30, 30) : Color.White;
                    comboBox.ForeColor = isDarkMode ? Color.White : Color.Black;
                }

                if (ctrl.HasChildren)
                {
                    CambiarColoresControles(ctrl.Controls);
                }
            }
        }

        private void InitializeLanguageSupport()
        {
            translations = new Dictionary<string, Dictionary<string, string>>
            {
                {
                    "Español", new Dictionary<string, string>
                    {
                        { "lblTitulo", "Sistema de Gestión Veterinaria" },
                        { "btnClientes", "Clientes" },
                        { "btnMascotas", "Mascotas" },
                        { "btnCitas", "Citas" },
                        { "btnFacturas", "Facturas" },
                        { "btnHistorial", "Historial Médico" },
                        { "btnVacunas", "Vacunas" }
                    }
                },
                {
                    "Inglés", new Dictionary<string, string>
                    {
                        { "lblTitulo", "Veterinary Management System" },
                        { "btnClientes", "Clients" },
                        { "btnMascotas", "Pets" },
                        { "btnCitas", "Appointments" },
                        { "btnFacturas", "Invoices" },
                        { "btnHistorial", "Medical History" },
                        { "btnVacunas", "Vaccines" }
                    }
                },
                {
                    "Portugués", new Dictionary<string, string>
                    {
                        { "lblTitulo", "Sistema de Gestão Veterinária" },
                        { "btnClientes", "Clientes" },
                        { "btnMascotas", "Animais de Estimação" },
                        { "btnCitas", "Compromissos" },
                        { "btnFacturas", "Faturas" },
                        { "btnHistorial", "Histórico Médico" },
                        { "btnVacunas", "Vacinas" }
                    }
                }
            };
        }

        private void ApplyTranslationsToAllForms(Dictionary<string, string> languageStrings)
        {
            ApplyTranslationsToControls(this.Controls, languageStrings);

            foreach (Form frm in this.MdiChildren)
            {
                ApplyTranslationsToControls(frm.Controls, languageStrings);
            }
        }

        private void ApplyTranslationsToControls(Control.ControlCollection controls, Dictionary<string, string> languageStrings)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is Label label && languageStrings.ContainsKey(label.Name))
                {
                    label.Text = languageStrings[label.Name];
                }
                else if (ctrl is Button button && languageStrings.ContainsKey(button.Name))
                {
                    button.Text = languageStrings[button.Name];
                }

                if (ctrl.HasChildren)
                {
                    ApplyTranslationsToControls(ctrl.Controls, languageStrings);
                }
            }
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmCliente");
        }

        private void btnMascotas_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmMascota");
        }

        private void btnCitas_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmCita");
        }

        private void btnFacturas_Click(object sender, EventArgs e)
        {
            SeleccionarClienteYMostrarFactura();
        }

        private void hOMEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }
            MostrarControlesInicio();
            panelMDIContainer.Visible = false;
        }
        private void cLIENTESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmCliente");
        }

        private void mASCOTASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmMascota");
        }

        private void cITASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmCita");
        }

        private void fACTURASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SeleccionarClienteYMostrarFactura();
        }

        private void rEGISTRARSEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmRegistrarme");
        }

        private async void frmLogin_LoginExitoso(object sender, frmLogin.LoginExitosoEventArgs e)
        {
            nombreUsuario = e.NombreUsuario;
            idUsuario = e.IdUsuario;

            this.Show();
            VerificarRecordatoriosIniciales();
        }
        private void VerificarRecordatoriosIniciales()
        {
            try
            {
                EjecutarGeneracionRecordatorios();

                // Obtener recordatorios pendientes para el usuario
                var recordatorios = objRecordatorio.ObtenerRecordatoriosPendientes(idUsuario);

                foreach (var recordatorio in recordatorios)
                {
                    MostrarNotificacion(recordatorio);
                    objRecordatorio.MarcarComoLeido(recordatorio.Id);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar recordatorios iniciales: {ex.Message}");
            }
        }
        private void EjecutarGeneracionRecordatorios()
        {
            try
            {
                // Llamar al procedimiento almacenado que genera los recordatorios
                objRecordatorio.GenerarRecordatoriosPendientes(idUsuario);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al generar recordatorios: {ex.Message}");
            }
        }
        private void MostrarNotificacion(CL_Recordatorio recordatorio)
        {
            // Usar un formulario personalizado para las notificaciones
            using (var notificacion = new frmNotificacion(recordatorio))
            {
                notificacion.ShowDialog();
            }
        }

        private void vETERINARIOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmVeterinario");

        }

        private void sERVICIOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmServicio");
        }


        private void clientesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmCliente");
        }

        private void veterinariosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmVeterinario");
        }

        private void rEGISTRARSEToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmRegistrarme");
        }

        private void moduloToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void facturasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SeleccionarClienteYMostrarFactura();
        }

        private void mascotasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmMascota");
        }

        private void historialMédicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmHistorialMedico");
        }



        private void atencionMédicaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmAtencionMedica");
        }

        private void reporteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmReporte");
        }

        private void aTENCIONMEDICAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario("frmAtencionMedica");
        }
    }
}