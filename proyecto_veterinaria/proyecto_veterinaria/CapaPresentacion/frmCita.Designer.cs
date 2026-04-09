namespace CapaPresentacion
{
    partial class frmCita
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            gbDatosCita = new GroupBox();
            lblFechaRegistro = new Label();
            label1 = new Label();
            cmbEstado = new ComboBox();
            dtpHoraCita = new DateTimePicker();
            cmbTipoVacuna = new ComboBox();
            lblTipoVacuna = new Label();
            txtApellidoCliente = new TextBox();
            lblApellidoCliente = new Label();
            lblNombreCliente = new Label();
            txtNombreCliente = new TextBox();
            lblCedula = new Label();
            txtCedula = new TextBox();
            txtObservaciones = new TextBox();
            lblObservaciones = new Label();
            dtpFechaCita = new DateTimePicker();
            lblFechaCita = new Label();
            cmbServicio = new ComboBox();
            lblServicio = new Label();
            cmbCliente = new ComboBox();
            lblCliente = new Label();
            gbListadoCitas = new GroupBox();
            btnLimpiarFiltros = new Button();
            dgvCitas = new DataGridView();
            btnBuscar = new Button();
            dtpBuscarFecha = new DateTimePicker();
            lblBuscarFecha = new Label();
            btnAgendar = new Button();
            btnCancelar = new Button();
            btnActualizar = new Button();
            btnNuevo = new Button();
            btnCalendarioCitas = new Button();
            gbAsignacionMascotas = new GroupBox();
            lblMascotasAsignadasACita = new Label();
            lblMascotasCliente = new Label();
            dgvMascotasAsignadas = new DataGridView();
            dgvMascotasDisponibles = new DataGridView();
            btnAsignarMascotas = new Button();
            btnQuitarMascota = new Button();
            gbDatosCita.SuspendLayout();
            gbListadoCitas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCitas).BeginInit();
            gbAsignacionMascotas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMascotasAsignadas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMascotasDisponibles).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitulo.Location = new Point(14, 10);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(162, 24);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de Citas";
            // 
            // gbDatosCita
            // 
            gbDatosCita.Controls.Add(lblFechaRegistro);
            gbDatosCita.Controls.Add(label1);
            gbDatosCita.Controls.Add(cmbEstado);
            gbDatosCita.Controls.Add(dtpHoraCita);
            gbDatosCita.Controls.Add(cmbTipoVacuna);
            gbDatosCita.Controls.Add(lblTipoVacuna);
            gbDatosCita.Controls.Add(txtApellidoCliente);
            gbDatosCita.Controls.Add(lblApellidoCliente);
            gbDatosCita.Controls.Add(lblNombreCliente);
            gbDatosCita.Controls.Add(txtNombreCliente);
            gbDatosCita.Controls.Add(lblCedula);
            gbDatosCita.Controls.Add(txtCedula);
            gbDatosCita.Controls.Add(txtObservaciones);
            gbDatosCita.Controls.Add(lblObservaciones);
            gbDatosCita.Controls.Add(dtpFechaCita);
            gbDatosCita.Controls.Add(lblFechaCita);
            gbDatosCita.Controls.Add(cmbServicio);
            gbDatosCita.Controls.Add(lblServicio);
            gbDatosCita.Controls.Add(cmbCliente);
            gbDatosCita.Controls.Add(lblCliente);
            gbDatosCita.Location = new Point(19, 37);
            gbDatosCita.Margin = new Padding(4, 3, 4, 3);
            gbDatosCita.Name = "gbDatosCita";
            gbDatosCita.Padding = new Padding(4, 3, 4, 3);
            gbDatosCita.Size = new Size(583, 304);
            gbDatosCita.TabIndex = 1;
            gbDatosCita.TabStop = false;
            gbDatosCita.Text = "Datos de la Cita";
            // 
            // lblFechaRegistro
            // 
            lblFechaRegistro.AutoSize = true;
            lblFechaRegistro.Location = new Point(250, 179);
            lblFechaRegistro.Name = "lblFechaRegistro";
            lblFechaRegistro.Size = new Size(84, 15);
            lblFechaRegistro.TabIndex = 25;
            lblFechaRegistro.Text = "Hora para cita:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 203);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 24;
            label1.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(124, 200);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(121, 23);
            cmbEstado.TabIndex = 23;
            // 
            // dtpHoraCita
            // 
            dtpHoraCita.Format = DateTimePickerFormat.Time;
            dtpHoraCita.Location = new Point(351, 179);
            dtpHoraCita.Name = "dtpHoraCita";
            dtpHoraCita.ShowUpDown = true;
            dtpHoraCita.Size = new Size(219, 23);
            dtpHoraCita.TabIndex = 22;
            // 
            // cmbTipoVacuna
            // 
            cmbTipoVacuna.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoVacuna.FormattingEnabled = true;
            cmbTipoVacuna.Location = new Point(124, 136);
            cmbTipoVacuna.Margin = new Padding(4, 3, 4, 3);
            cmbTipoVacuna.Name = "cmbTipoVacuna";
            cmbTipoVacuna.Size = new Size(408, 23);
            cmbTipoVacuna.TabIndex = 21;
            // 
            // lblTipoVacuna
            // 
            lblTipoVacuna.AutoSize = true;
            lblTipoVacuna.Location = new Point(7, 139);
            lblTipoVacuna.Margin = new Padding(4, 0, 4, 0);
            lblTipoVacuna.Name = "lblTipoVacuna";
            lblTipoVacuna.Size = new Size(90, 15);
            lblTipoVacuna.TabIndex = 20;
            lblTipoVacuna.Text = "Tipo de vacuna:";
            // 
            // txtApellidoCliente
            // 
            txtApellidoCliente.Location = new Point(423, 40);
            txtApellidoCliente.Name = "txtApellidoCliente";
            txtApellidoCliente.ReadOnly = true;
            txtApellidoCliente.Size = new Size(147, 23);
            txtApellidoCliente.TabIndex = 15;
            // 
            // lblApellidoCliente
            // 
            lblApellidoCliente.AutoSize = true;
            lblApellidoCliente.Location = new Point(366, 40);
            lblApellidoCliente.Name = "lblApellidoCliente";
            lblApellidoCliente.Size = new Size(51, 15);
            lblApellidoCliente.TabIndex = 14;
            lblApellidoCliente.Text = "Apellido";
            // 
            // lblNombreCliente
            // 
            lblNombreCliente.AutoSize = true;
            lblNombreCliente.Location = new Point(366, 19);
            lblNombreCliente.Name = "lblNombreCliente";
            lblNombreCliente.Size = new Size(51, 15);
            lblNombreCliente.TabIndex = 13;
            lblNombreCliente.Text = "Nombre";
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.Location = new Point(423, 16);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.ReadOnly = true;
            txtNombreCliente.Size = new Size(147, 23);
            txtNombreCliente.TabIndex = 12;
            // 
            // lblCedula
            // 
            lblCedula.AutoSize = true;
            lblCedula.Location = new Point(225, 35);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(44, 15);
            lblCedula.TabIndex = 11;
            lblCedula.Text = "Cedula";
            // 
            // txtCedula
            // 
            txtCedula.Location = new Point(275, 32);
            txtCedula.Name = "txtCedula";
            txtCedula.ReadOnly = true;
            txtCedula.Size = new Size(82, 23);
            txtCedula.TabIndex = 10;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(124, 231);
            txtObservaciones.Margin = new Padding(4, 3, 4, 3);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(446, 67);
            txtObservaciones.TabIndex = 9;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(8, 234);
            lblObservaciones.Margin = new Padding(4, 0, 4, 0);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(87, 15);
            lblObservaciones.TabIndex = 8;
            lblObservaciones.Text = "Observaciones:";
            // 
            // dtpFechaCita
            // 
            dtpFechaCita.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaCita.Format = DateTimePickerFormat.Custom;
            dtpFechaCita.Location = new Point(124, 173);
            dtpFechaCita.Margin = new Padding(4, 3, 4, 3);
            dtpFechaCita.Name = "dtpFechaCita";
            dtpFechaCita.Size = new Size(82, 23);
            dtpFechaCita.TabIndex = 7;
            // 
            // lblFechaCita
            // 
            lblFechaCita.AutoSize = true;
            lblFechaCita.Location = new Point(7, 173);
            lblFechaCita.Margin = new Padding(4, 0, 4, 0);
            lblFechaCita.Name = "lblFechaCita";
            lblFechaCita.Size = new Size(89, 15);
            lblFechaCita.TabIndex = 6;
            lblFechaCita.Text = "Fecha para cita:";
            // 
            // cmbServicio
            // 
            cmbServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServicio.FormattingEnabled = true;
            cmbServicio.Location = new Point(124, 101);
            cmbServicio.Margin = new Padding(4, 3, 4, 3);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(408, 23);
            cmbServicio.TabIndex = 5;
            // 
            // lblServicio
            // 
            lblServicio.AutoSize = true;
            lblServicio.Location = new Point(7, 104);
            lblServicio.Margin = new Padding(4, 0, 4, 0);
            lblServicio.Name = "lblServicio";
            lblServicio.Size = new Size(51, 15);
            lblServicio.TabIndex = 4;
            lblServicio.Text = "Servicio:";
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(124, 32);
            cmbCliente.Margin = new Padding(4, 3, 4, 3);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(94, 23);
            cmbCliente.TabIndex = 1;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(7, 35);
            lblCliente.Margin = new Padding(4, 0, 4, 0);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(47, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // gbListadoCitas
            // 
            gbListadoCitas.Controls.Add(btnLimpiarFiltros);
            gbListadoCitas.Controls.Add(dgvCitas);
            gbListadoCitas.Controls.Add(btnBuscar);
            gbListadoCitas.Controls.Add(dtpBuscarFecha);
            gbListadoCitas.Controls.Add(lblBuscarFecha);
            gbListadoCitas.Location = new Point(27, 530);
            gbListadoCitas.Margin = new Padding(4, 3, 4, 3);
            gbListadoCitas.Name = "gbListadoCitas";
            gbListadoCitas.Padding = new Padding(4, 3, 4, 3);
            gbListadoCitas.Size = new Size(933, 229);
            gbListadoCitas.TabIndex = 2;
            gbListadoCitas.TabStop = false;
            gbListadoCitas.Text = "Listado de Citas";
            // 
            // btnLimpiarFiltros
            // 
            btnLimpiarFiltros.Location = new Point(466, 23);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size = new Size(117, 28);
            btnLimpiarFiltros.TabIndex = 4;
            btnLimpiarFiltros.Text = "Limpiar filtros";
            btnLimpiarFiltros.UseVisualStyleBackColor = true;
            btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;
            // 
            // dgvCitas
            // 
            dgvCitas.AllowUserToAddRows = false;
            dgvCitas.AllowUserToDeleteRows = false;
            dgvCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCitas.Location = new Point(8, 57);
            dgvCitas.Margin = new Padding(4, 3, 4, 3);
            dgvCitas.Name = "dgvCitas";
            dgvCitas.ReadOnly = true;
            dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCitas.Size = new Size(910, 157);
            dgvCitas.TabIndex = 3;
            dgvCitas.CellContentClick += dgvCitas_CellContentClick;
            dgvCitas.CellClick += dgvCitas_CellClick;             // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(350, 23);
            btnBuscar.Margin = new Padding(4, 3, 4, 3);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(88, 27);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dtpBuscarFecha
            // 
            dtpBuscarFecha.Format = DateTimePickerFormat.Short;
            dtpBuscarFecha.Location = new Point(140, 23);
            dtpBuscarFecha.Margin = new Padding(4, 3, 4, 3);
            dtpBuscarFecha.Name = "dtpBuscarFecha";
            dtpBuscarFecha.Size = new Size(174, 23);
            dtpBuscarFecha.TabIndex = 1;
            // 
            // lblBuscarFecha
            // 
            lblBuscarFecha.AutoSize = true;
            lblBuscarFecha.Location = new Point(23, 29);
            lblBuscarFecha.Margin = new Padding(4, 0, 4, 0);
            lblBuscarFecha.Name = "lblBuscarFecha";
            lblBuscarFecha.Size = new Size(100, 15);
            lblBuscarFecha.TabIndex = 0;
            lblBuscarFecha.Text = "Buscar por Fecha:";
            // 
            // btnAgendar
            // 
            btnAgendar.Location = new Point(642, 115);
            btnAgendar.Margin = new Padding(4, 3, 4, 3);
            btnAgendar.Name = "btnAgendar";
            btnAgendar.Size = new Size(117, 35);
            btnAgendar.TabIndex = 3;
            btnAgendar.Text = "Agendar Cita";
            btnAgendar.UseVisualStyleBackColor = true;
            btnAgendar.Click += btnAgendar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(642, 173);
            btnCancelar.Margin = new Padding(4, 3, 4, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(117, 35);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar Cita";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(643, 226);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(116, 34);
            btnActualizar.TabIndex = 5;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(642, 68);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(117, 32);
            btnNuevo.TabIndex = 6;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnCalendarioCitas
            // 
            btnCalendarioCitas.Location = new Point(648, 287);
            btnCalendarioCitas.Name = "btnCalendarioCitas";
            btnCalendarioCitas.Size = new Size(149, 34);
            btnCalendarioCitas.TabIndex = 7;
            btnCalendarioCitas.Text = "Ver calendario de citas";
            btnCalendarioCitas.UseVisualStyleBackColor = true;
            btnCalendarioCitas.Click += btnCalendarioCitas_Click;
            // 
            // gbAsignacionMascotas
            // 
            gbAsignacionMascotas.Controls.Add(lblMascotasAsignadasACita);
            gbAsignacionMascotas.Controls.Add(lblMascotasCliente);
            gbAsignacionMascotas.Controls.Add(dgvMascotasAsignadas);
            gbAsignacionMascotas.Controls.Add(dgvMascotasDisponibles);
            gbAsignacionMascotas.Controls.Add(btnAsignarMascotas);
            gbAsignacionMascotas.Controls.Add(btnQuitarMascota);
            gbAsignacionMascotas.Location = new Point(26, 347);
            gbAsignacionMascotas.Name = "gbAsignacionMascotas";
            gbAsignacionMascotas.Size = new Size(919, 177);
            gbAsignacionMascotas.TabIndex = 0;
            gbAsignacionMascotas.TabStop = false;
            gbAsignacionMascotas.Text = "Asignación de Mascotas";
            // 
            // lblMascotasAsignadasACita
            // 
            lblMascotasAsignadasACita.AutoSize = true;
            lblMascotasAsignadasACita.Location = new Point(443, 26);
            lblMascotasAsignadasACita.Name = "lblMascotasAsignadasACita";
            lblMascotasAsignadasACita.Size = new Size(158, 15);
            lblMascotasAsignadasACita.TabIndex = 5;
            lblMascotasAsignadasACita.Text = "Mascotas asignadas a la cita:";
            // 
            // lblMascotasCliente
            // 
            lblMascotasCliente.AutoSize = true;
            lblMascotasCliente.Location = new Point(13, 26);
            lblMascotasCliente.Name = "lblMascotasCliente";
            lblMascotasCliente.Size = new Size(163, 15);
            lblMascotasCliente.TabIndex = 4;
            lblMascotasCliente.Text = "Clientes tiene estas mascotas:";
            // 
            // dgvMascotasAsignadas
            // 
            dgvMascotasAsignadas.Location = new Point(442, 51);
            dgvMascotasAsignadas.Name = "dgvMascotasAsignadas";
            dgvMascotasAsignadas.Size = new Size(462, 111);
            dgvMascotasAsignadas.TabIndex = 0;
            // 
            // dgvMascotasDisponibles
            // 
            dgvMascotasDisponibles.Location = new Point(9, 51);
            dgvMascotasDisponibles.Name = "dgvMascotasDisponibles";
            dgvMascotasDisponibles.Size = new Size(410, 111);
            dgvMascotasDisponibles.TabIndex = 1;
            // 
            // btnAsignarMascotas
            // 
            btnAsignarMascotas.Location = new Point(312, 22);
            btnAsignarMascotas.Name = "btnAsignarMascotas";
            btnAsignarMascotas.Size = new Size(75, 23);
            btnAsignarMascotas.TabIndex = 2;
            btnAsignarMascotas.Text = "Asignar";
            btnAsignarMascotas.Click += btnAsignarMascotas_Click;
            // 
            // btnQuitarMascota
            // 
            btnQuitarMascota.Location = new Point(829, 22);
            btnQuitarMascota.Name = "btnQuitarMascota";
            btnQuitarMascota.Size = new Size(75, 23);
            btnQuitarMascota.TabIndex = 3;
            btnQuitarMascota.Text = "Quitar";
            btnQuitarMascota.Click += btnQuitarMascota_Click;
            // 
            // frmCita
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(973, 771);
            Controls.Add(gbAsignacionMascotas);
            Controls.Add(btnCalendarioCitas);
            Controls.Add(btnNuevo);
            Controls.Add(btnActualizar);
            Controls.Add(btnCancelar);
            Controls.Add(btnAgendar);
            Controls.Add(gbListadoCitas);
            Controls.Add(gbDatosCita);
            Controls.Add(lblTitulo);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmCita";
            Text = "Gestión de Citas Veterinarias";
            Load += frmCita_Load;
            gbDatosCita.ResumeLayout(false);
            gbDatosCita.PerformLayout();
            gbListadoCitas.ResumeLayout(false);
            gbListadoCitas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCitas).EndInit();
            gbAsignacionMascotas.ResumeLayout(false);
            gbAsignacionMascotas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMascotasAsignadas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMascotasDisponibles).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox gbDatosCita;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.GroupBox gbListadoCitas;
        private System.Windows.Forms.DataGridView dgvCitas;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DateTimePicker dtpBuscarFecha;
        private System.Windows.Forms.Label lblBuscarFecha;
        private System.Windows.Forms.Button btnAgendar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ComboBox cmbServicio;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.DateTimePicker dtpFechaCita;
        private System.Windows.Forms.Label lblFechaCita;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Label lblObservaciones;
        private Label lblCedula;
        private TextBox txtCedula;
        private TextBox txtApellidoCliente;
        private Label lblApellidoCliente;
        private Label lblNombreCliente;
        private TextBox txtNombreCliente;
        private ComboBox cmbTipoVacuna;
        private Label lblTipoVacuna;
        private Button btnActualizar;
        private DateTimePicker dtpHoraCita;
        private ComboBox cmbEstado;
        private Label label1;
        private Label lblFechaRegistro;
        private Button btnNuevo;
        private Button btnLimpiarFiltros;
        private Button btnCalendarioCitas;
        private GroupBox gbAsignacionMascotas;
        private DataGridView dgvMascotasAsignadas;
        private DataGridView dgvMascotasDisponibles;
        private Button btnQuitarMascota;
        private Button btnCancelarMascota;
        private Button btnAsignarMascotas;
        private Label lblMascotasCliente;
        private Label lblMascotasAsignadasACita;
    }
}