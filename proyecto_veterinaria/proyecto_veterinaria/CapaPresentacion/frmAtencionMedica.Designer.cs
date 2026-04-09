namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmAtencionMedica
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbServicio;
        private ComboBox cmbVeterinario;
        private ComboBox cmbCita;
        private ComboBox cmbCliente;
        private DateTimePicker dtpFechaServicio;
        private DataGridView dgvMascotasConCita;
        private DataGridView dgvMedicamentos;
        private DataGridView dgvInstrumentos;
        private TextBox txtMascotaSeleccionada;
        private TextBox txtDiagnostico;
        private TextBox txtTratamiento;
        private TextBox txtObservacionesServicio;
        private Button btnAgregarMedicamento;
        private Button btnEliminarMedicamento;
        private Button btnAgregarInstrumento;
        private Button btnEliminarInstrumento;
        private Button btnGuardarServicio;
        private Button btnNuevo;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cmbServicio = new ComboBox();
            cmbVeterinario = new ComboBox();
            cmbCita = new ComboBox();
            cmbCliente = new ComboBox();
            dtpFechaServicio = new DateTimePicker();
            dgvMascotasConCita = new DataGridView();
            dgvMedicamentos = new DataGridView();
            dgvInstrumentos = new DataGridView();
            txtMascotaSeleccionada = new TextBox();
            txtDiagnostico = new TextBox();
            txtTratamiento = new TextBox();
            txtObservacionesServicio = new TextBox();
            btnAgregarMedicamento = new Button();
            btnEliminarMedicamento = new Button();
            btnAgregarInstrumento = new Button();
            btnEliminarInstrumento = new Button();
            btnGuardarServicio = new Button();
            btnNuevo = new Button();
            btnCancelar = new Button();
            lblServiciosDisponibles = new Label();
            lblVeterinariosDisponibles = new Label();
            lblCitaDisponibles = new Label();
            lblClientesConCitas = new Label();
            lblMascotaSeleccionada = new Label();
            lblDiagnostico = new Label();
            lblTratamiento = new Label();
            label1 = new Label();
            lblFechaServicio = new Label();
            lblMascotaConCita = new Label();
            label2 = new Label();
            lblMedicamento = new Label();
            dgvAtencionMedica = new DataGridView();
            btnHistorialMedico = new Button();
            gbVacuna = new GroupBox();
            dtpProximaAplicacion = new DateTimePicker();
            label12 = new Label();
            dtpFechaAplicacion = new DateTimePicker();
            label11 = new Label();
            txtPeriodoMeses = new TextBox();
            label10 = new Label();
            txtDescripcionVacuna = new TextBox();
            label9 = new Label();
            txtNombreVacuna = new TextBox();
            label8 = new Label();
            cmbVacuna = new ComboBox();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMascotasConCita).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInstrumentos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAtencionMedica).BeginInit();
            gbVacuna.SuspendLayout();
            SuspendLayout();
            // 
            // cmbServicio
            // 
            cmbServicio.Location = new Point(135, 19);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(167, 23);
            cmbServicio.TabIndex = 3;
            cmbServicio.SelectedIndexChanged += cmbServicio_SelectedIndexChanged;
            // 
            // cmbVeterinario
            // 
            cmbVeterinario.Location = new Point(145, 60);
            cmbVeterinario.Name = "cmbVeterinario";
            cmbVeterinario.Size = new Size(157, 23);
            cmbVeterinario.TabIndex = 4;
            cmbVeterinario.SelectedIndexChanged += cmbVeterinario_SelectedIndexChanged;
            // 
            // cmbCita
            // 
            cmbCita.Location = new Point(122, 100);
            cmbCita.Name = "cmbCita";
            cmbCita.Size = new Size(180, 23);
            cmbCita.TabIndex = 5;
            cmbCita.SelectedIndexChanged += cmbCita_SelectedIndexChanged;
            // 
            // cmbCliente
            // 
            cmbCliente.Location = new Point(122, 140);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(180, 23);
            cmbCliente.TabIndex = 6;
            // 
            // dtpFechaServicio
            // 
            dtpFechaServicio.Format = DateTimePickerFormat.Short;
            dtpFechaServicio.Location = new Point(122, 174);
            dtpFechaServicio.Name = "dtpFechaServicio";
            dtpFechaServicio.Size = new Size(118, 23);
            dtpFechaServicio.TabIndex = 7;
            // 
            // dgvMascotasConCita
            // 
            dgvMascotasConCita.Location = new Point(12, 252);
            dgvMascotasConCita.Name = "dgvMascotasConCita";
            dgvMascotasConCita.Size = new Size(419, 77);
            dgvMascotasConCita.TabIndex = 8;
            dgvMascotasConCita.CellClick += dgvMascotasConCita_CellClick;
            // 
            // dgvMedicamentos
            // 
            dgvMedicamentos.Location = new Point(12, 373);
            dgvMedicamentos.Name = "dgvMedicamentos";
            dgvMedicamentos.Size = new Size(416, 121);
            dgvMedicamentos.TabIndex = 9;
            // 
            // dgvInstrumentos
            // 
            dgvInstrumentos.Location = new Point(459, 252);
            dgvInstrumentos.Name = "dgvInstrumentos";
            dgvInstrumentos.Size = new Size(498, 77);
            dgvInstrumentos.TabIndex = 10;
            // 
            // txtMascotaSeleccionada
            // 
            txtMascotaSeleccionada.Location = new Point(452, 25);
            txtMascotaSeleccionada.Name = "txtMascotaSeleccionada";
            txtMascotaSeleccionada.Size = new Size(157, 23);
            txtMascotaSeleccionada.TabIndex = 11;
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.Location = new Point(452, 65);
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.Size = new Size(157, 23);
            txtDiagnostico.TabIndex = 12;
            // 
            // txtTratamiento
            // 
            txtTratamiento.Location = new Point(452, 105);
            txtTratamiento.Name = "txtTratamiento";
            txtTratamiento.Size = new Size(157, 23);
            txtTratamiento.TabIndex = 13;
            // 
            // txtObservacionesServicio
            // 
            txtObservacionesServicio.Location = new Point(484, 145);
            txtObservacionesServicio.Name = "txtObservacionesServicio";
            txtObservacionesServicio.Size = new Size(125, 23);
            txtObservacionesServicio.TabIndex = 14;
            // 
            // btnAgregarMedicamento
            // 
            btnAgregarMedicamento.Location = new Point(12, 500);
            btnAgregarMedicamento.Name = "btnAgregarMedicamento";
            btnAgregarMedicamento.Size = new Size(128, 53);
            btnAgregarMedicamento.TabIndex = 34;
            btnAgregarMedicamento.Text = "Agregar medicamento";
            btnAgregarMedicamento.Click += btnAgregarMedicamento_Click;
            // 
            // btnEliminarMedicamento
            // 
            btnEliminarMedicamento.Location = new Point(298, 500);
            btnEliminarMedicamento.Name = "btnEliminarMedicamento";
            btnEliminarMedicamento.Size = new Size(102, 53);
            btnEliminarMedicamento.TabIndex = 16;
            btnEliminarMedicamento.Text = "Eliminar Medicamento";
            btnEliminarMedicamento.Click += btnEliminarMedicamento_Click;
            // 
            // btnAgregarInstrumento
            // 
            btnAgregarInstrumento.Location = new Point(468, 336);
            btnAgregarInstrumento.Name = "btnAgregarInstrumento";
            btnAgregarInstrumento.Size = new Size(128, 34);
            btnAgregarInstrumento.TabIndex = 17;
            btnAgregarInstrumento.Text = "Agregar Instrumento";
            btnAgregarInstrumento.Click += btnAgregarInstrumento_Click;
            // 
            // btnEliminarInstrumento
            // 
            btnEliminarInstrumento.Location = new Point(747, 336);
            btnEliminarInstrumento.Name = "btnEliminarInstrumento";
            btnEliminarInstrumento.Size = new Size(175, 34);
            btnEliminarInstrumento.TabIndex = 18;
            btnEliminarInstrumento.Text = "Eliminar Instrumento";
            btnEliminarInstrumento.Click += btnEliminarInstrumento_Click;
            // 
            // btnGuardarServicio
            // 
            btnGuardarServicio.Location = new Point(809, 558);
            btnGuardarServicio.Name = "btnGuardarServicio";
            btnGuardarServicio.Size = new Size(168, 30);
            btnGuardarServicio.TabIndex = 19;
            btnGuardarServicio.Text = "Guardar Servicio";
            btnGuardarServicio.Click += btnGuardarServicio_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(679, 554);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(100, 33);
            btnNuevo.TabIndex = 20;
            btnNuevo.Text = "Nuevo";
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(548, 554);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 28);
            btnCancelar.TabIndex = 21;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblServiciosDisponibles
            // 
            lblServiciosDisponibles.AutoSize = true;
            lblServiciosDisponibles.Location = new Point(8, 23);
            lblServiciosDisponibles.Name = "lblServiciosDisponibles";
            lblServiciosDisponibles.Size = new Size(116, 15);
            lblServiciosDisponibles.TabIndex = 22;
            lblServiciosDisponibles.Text = "Servicios disponibles";
            // 
            // lblVeterinariosDisponibles
            // 
            lblVeterinariosDisponibles.AutoSize = true;
            lblVeterinariosDisponibles.Location = new Point(8, 62);
            lblVeterinariosDisponibles.Name = "lblVeterinariosDisponibles";
            lblVeterinariosDisponibles.Size = new Size(131, 15);
            lblVeterinariosDisponibles.TabIndex = 23;
            lblVeterinariosDisponibles.Text = "Veterinarios disponibles";
            // 
            // lblCitaDisponibles
            // 
            lblCitaDisponibles.AutoSize = true;
            lblCitaDisponibles.Location = new Point(8, 108);
            lblCitaDisponibles.Name = "lblCitaDisponibles";
            lblCitaDisponibles.Size = new Size(96, 15);
            lblCitaDisponibles.TabIndex = 24;
            lblCitaDisponibles.Text = "Citas disponibles";
            // 
            // lblClientesConCitas
            // 
            lblClientesConCitas.AutoSize = true;
            lblClientesConCitas.Location = new Point(8, 148);
            lblClientesConCitas.Name = "lblClientesConCitas";
            lblClientesConCitas.Size = new Size(101, 15);
            lblClientesConCitas.TabIndex = 25;
            lblClientesConCitas.Text = "Cédula del cliente";
            // 
            // lblMascotaSeleccionada
            // 
            lblMascotaSeleccionada.AutoSize = true;
            lblMascotaSeleccionada.Location = new Point(320, 29);
            lblMascotaSeleccionada.Name = "lblMascotaSeleccionada";
            lblMascotaSeleccionada.Size = new Size(126, 15);
            lblMascotaSeleccionada.TabIndex = 26;
            lblMascotaSeleccionada.Text = "Mascota seleccionada:";
            lblMascotaSeleccionada.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblDiagnostico
            // 
            lblDiagnostico.AutoSize = true;
            lblDiagnostico.Location = new Point(328, 65);
            lblDiagnostico.Name = "lblDiagnostico";
            lblDiagnostico.Size = new Size(70, 15);
            lblDiagnostico.TabIndex = 27;
            lblDiagnostico.Text = "Diagnóstico";
            // 
            // lblTratamiento
            // 
            lblTratamiento.AutoSize = true;
            lblTratamiento.Location = new Point(325, 103);
            lblTratamiento.Name = "lblTratamiento";
            lblTratamiento.Size = new Size(70, 15);
            lblTratamiento.TabIndex = 28;
            lblTratamiento.Text = "Tratamiento";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(325, 150);
            label1.Name = "label1";
            label1.Size = new Size(153, 15);
            label1.TabIndex = 29;
            label1.Text = "Observaciones con servicio:";
            // 
            // lblFechaServicio
            // 
            lblFechaServicio.AutoSize = true;
            lblFechaServicio.Location = new Point(12, 180);
            lblFechaServicio.Name = "lblFechaServicio";
            lblFechaServicio.Size = new Size(97, 15);
            lblFechaServicio.TabIndex = 30;
            lblFechaServicio.Text = "Fecha de servicio";
            // 
            // lblMascotaConCita
            // 
            lblMascotaConCita.AutoSize = true;
            lblMascotaConCita.Location = new Point(12, 221);
            lblMascotaConCita.Name = "lblMascotaConCita";
            lblMascotaConCita.Size = new Size(100, 15);
            lblMascotaConCita.TabIndex = 31;
            lblMascotaConCita.Text = "Mascota con cita:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(459, 221);
            label2.Name = "label2";
            label2.Size = new Size(128, 15);
            label2.TabIndex = 32;
            label2.Text = "Instrumentos médicos:";
            // 
            // lblMedicamento
            // 
            lblMedicamento.AutoSize = true;
            lblMedicamento.Location = new Point(12, 346);
            lblMedicamento.Name = "lblMedicamento";
            lblMedicamento.Size = new Size(86, 15);
            lblMedicamento.TabIndex = 33;
            lblMedicamento.Text = "Medicamentos";
            // 
            // dgvAtencionMedica
            // 
            dgvAtencionMedica.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAtencionMedica.Location = new Point(459, 376);
            dgvAtencionMedica.Name = "dgvAtencionMedica";
            dgvAtencionMedica.RowTemplate.Height = 25;
            dgvAtencionMedica.Size = new Size(518, 172);
            dgvAtencionMedica.TabIndex = 35;
            dgvAtencionMedica.CellClick += dgvAtencionMedica_CellClick;
            // 
            // btnHistorialMedico
            // 
            btnHistorialMedico.Location = new Point(246, 177);
            btnHistorialMedico.Name = "btnHistorialMedico";
            btnHistorialMedico.Size = new Size(75, 55);
            btnHistorialMedico.TabIndex = 36;
            btnHistorialMedico.Text = "Ver historial médico";
            btnHistorialMedico.UseVisualStyleBackColor = true;
            btnHistorialMedico.Click += btnHistorialMedico_Click;
            // 
            // gbVacuna
            // 
            gbVacuna.Controls.Add(dtpProximaAplicacion);
            gbVacuna.Controls.Add(label12);
            gbVacuna.Controls.Add(dtpFechaAplicacion);
            gbVacuna.Controls.Add(label11);
            gbVacuna.Controls.Add(txtPeriodoMeses);
            gbVacuna.Controls.Add(label10);
            gbVacuna.Controls.Add(txtDescripcionVacuna);
            gbVacuna.Controls.Add(label9);
            gbVacuna.Controls.Add(txtNombreVacuna);
            gbVacuna.Controls.Add(label8);
            gbVacuna.Controls.Add(cmbVacuna);
            gbVacuna.Controls.Add(label7);
            gbVacuna.Location = new Point(627, 12);
            gbVacuna.Name = "gbVacuna";
            gbVacuna.Size = new Size(350, 234);
            gbVacuna.TabIndex = 20;
            gbVacuna.TabStop = false;
            gbVacuna.Text = "Información de Vacuna";
            gbVacuna.Visible = false;
            // 
            // dtpProximaAplicacion
            // 
            dtpProximaAplicacion.Format = DateTimePickerFormat.Short;
            dtpProximaAplicacion.Location = new Point(150, 199);
            dtpProximaAplicacion.Name = "dtpProximaAplicacion";
            dtpProximaAplicacion.Size = new Size(180, 23);
            dtpProximaAplicacion.TabIndex = 11;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(17, 205);
            label12.Name = "label12";
            label12.Size = new Size(113, 15);
            label12.TabIndex = 10;
            label12.Text = "Próxima Aplicación:";
            // 
            // dtpFechaAplicacion
            // 
            dtpFechaAplicacion.Format = DateTimePickerFormat.Short;
            dtpFechaAplicacion.Location = new Point(150, 168);
            dtpFechaAplicacion.Name = "dtpFechaAplicacion";
            dtpFechaAplicacion.Size = new Size(180, 23);
            dtpFechaAplicacion.TabIndex = 9;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(17, 176);
            label11.Name = "label11";
            label11.Size = new Size(116, 15);
            label11.TabIndex = 8;
            label11.Text = "Fecha de Aplicación:";
            // 
            // txtPeriodoMeses
            // 
            txtPeriodoMeses.Location = new Point(150, 140);
            txtPeriodoMeses.Name = "txtPeriodoMeses";
            txtPeriodoMeses.ReadOnly = true;
            txtPeriodoMeses.Size = new Size(50, 23);
            txtPeriodoMeses.TabIndex = 7;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(20, 143);
            label10.Name = "label10";
            label10.Size = new Size(95, 15);
            label10.TabIndex = 6;
            label10.Text = "Período (meses):";
            // 
            // txtDescripcionVacuna
            // 
            txtDescripcionVacuna.Location = new Point(150, 80);
            txtDescripcionVacuna.Multiline = true;
            txtDescripcionVacuna.Name = "txtDescripcionVacuna";
            txtDescripcionVacuna.ReadOnly = true;
            txtDescripcionVacuna.Size = new Size(180, 50);
            txtDescripcionVacuna.TabIndex = 5;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(20, 88);
            label9.Name = "label9";
            label9.Size = new Size(72, 15);
            label9.TabIndex = 4;
            label9.Text = "Descripción:";
            // 
            // txtNombreVacuna
            // 
            txtNombreVacuna.Location = new Point(150, 51);
            txtNombreVacuna.Name = "txtNombreVacuna";
            txtNombreVacuna.ReadOnly = true;
            txtNombreVacuna.Size = new Size(180, 23);
            txtNombreVacuna.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(20, 56);
            label8.Name = "label8";
            label8.Size = new Size(54, 15);
            label8.TabIndex = 2;
            label8.Text = "Nombre:";
            // 
            // cmbVacuna
            // 
            cmbVacuna.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVacuna.FormattingEnabled = true;
            cmbVacuna.Location = new Point(150, 21);
            cmbVacuna.Name = "cmbVacuna";
            cmbVacuna.Size = new Size(180, 23);
            cmbVacuna.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(20, 24);
            label7.Name = "label7";
            label7.Size = new Size(107, 15);
            label7.TabIndex = 0;
            label7.Text = "Seleccione Vacuna:";
            // 
            // frmAtencionMedica
            // 
            ClientSize = new Size(1000, 600);
            Controls.Add(btnHistorialMedico);
            Controls.Add(dgvAtencionMedica);
            Controls.Add(lblMedicamento);
            Controls.Add(label2);
            Controls.Add(lblMascotaConCita);
            Controls.Add(lblFechaServicio);
            Controls.Add(label1);
            Controls.Add(lblTratamiento);
            Controls.Add(lblDiagnostico);
            Controls.Add(lblMascotaSeleccionada);
            Controls.Add(lblClientesConCitas);
            Controls.Add(lblCitaDisponibles);
            Controls.Add(lblVeterinariosDisponibles);
            Controls.Add(lblServiciosDisponibles);
            Controls.Add(cmbServicio);
            Controls.Add(cmbVeterinario);
            Controls.Add(cmbCita);
            Controls.Add(cmbCliente);
            Controls.Add(dtpFechaServicio);
            Controls.Add(dgvMascotasConCita);
            Controls.Add(dgvMedicamentos);
            Controls.Add(dgvInstrumentos);
            Controls.Add(txtMascotaSeleccionada);
            Controls.Add(txtDiagnostico);
            Controls.Add(txtTratamiento);
            Controls.Add(txtObservacionesServicio);
            Controls.Add(btnAgregarMedicamento);
            Controls.Add(btnEliminarMedicamento);
            Controls.Add(btnAgregarInstrumento);
            Controls.Add(btnEliminarInstrumento);
            Controls.Add(btnGuardarServicio);
            Controls.Add(gbVacuna);
            Controls.Add(btnNuevo);
            Controls.Add(btnCancelar);
            Name = "frmAtencionMedica";
            Text = "Atención médica";
            Load += frmAtencionMedica_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMascotasConCita).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInstrumentos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAtencionMedica).EndInit();
            gbVacuna.ResumeLayout(false);
            gbVacuna.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblServiciosDisponibles;
        private Label lblVeterinariosDisponibles;
        private Label lblCitaDisponibles;
        private Label lblClientesConCitas;
        private Label lblMascotaSeleccionada;
        private Label lblDiagnostico;
        private Label lblTratamiento;
        private Label label1;
        private Label lblFechaServicio;
        private Label lblMascotaConCita;
        private Label label2;
        private Label lblMedicamento;
        private DataGridView dgvAtencionMedica;
        private Button btnHistorialMedico;
        private System.Windows.Forms.GroupBox gbVacuna;
        private System.Windows.Forms.DateTimePicker dtpProximaAplicacion;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpFechaAplicacion;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtPeriodoMeses;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtDescripcionVacuna;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtNombreVacuna;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbVacuna;
        private System.Windows.Forms.Label label7;


    }
}

