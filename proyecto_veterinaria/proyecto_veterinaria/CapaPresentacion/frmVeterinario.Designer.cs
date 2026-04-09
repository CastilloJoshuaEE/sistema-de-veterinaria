namespace proyecto_veterinaria.CapaPresentacion { 
    partial class frmVeterinario : Form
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

        private void InitializeComponent()
        {
            lblID = new Label();
            txtIdVeterinario = new TextBox();
            lblNombre = new Label();
            txtNombreVeterinario = new TextBox();
            lblEmail = new Label();
            txtEmailVeterinario = new TextBox();
            btnGrabar = new Button();
            btnEliminar = new Button();
            dgvVeterinarios = new DataGridView();
            btnNuevo = new Button();
            lblTelefono = new Label();
            txtTelefonoVeterinario = new TextBox();
            txtCedulaVeterinario = new TextBox();
            lblCedulaVeterinario = new Label();
            groupBox2 = new GroupBox();
            lblEspecialidad = new Label();
            txtApellidoVeterinario = new TextBox();
            lblDireccion = new Label();
            label1 = new Label();
            txtDireccionVeterinario = new TextBox();
            txtPagoMensual = new TextBox();
            cmbEspecialidad = new ComboBox();
            lblPagoMensual = new Label();
            groupBox3 = new GroupBox();
            lblEncabezado = new Label();
            groupBox4 = new GroupBox();
            btnLimpiarFiltros = new Button();
            btnBuscar = new Button();
            txtFiltro = new TextBox();
            rbNombre = new RadioButton();
            rbEspecialidad = new RadioButton();
            rbCedula = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)dgvVeterinarios).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblID.Location = new Point(10, 37);
            lblID.Margin = new Padding(4, 0, 4, 0);
            lblID.Name = "lblID";
            lblID.Size = new Size(22, 15);
            lblID.TabIndex = 0;
            lblID.Text = "ID:";
            // 
            // txtIdVeterinario
            // 
            txtIdVeterinario.Location = new Point(72, 35);
            txtIdVeterinario.Margin = new Padding(4, 3, 4, 3);
            txtIdVeterinario.Name = "txtIdVeterinario";
            txtIdVeterinario.ReadOnly = true;
            txtIdVeterinario.Size = new Size(132, 23);
            txtIdVeterinario.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblNombre.Location = new Point(9, 70);
            lblNombre.Margin = new Padding(4, 0, 4, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(55, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombreVeterinario
            // 
            txtNombreVeterinario.Location = new Point(72, 67);
            txtNombreVeterinario.Margin = new Padding(4, 3, 4, 3);
            txtNombreVeterinario.Name = "txtNombreVeterinario";
            txtNombreVeterinario.Size = new Size(132, 23);
            txtNombreVeterinario.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblEmail.Location = new Point(9, 105);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(42, 15);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            // 
            // txtEmailVeterinario
            // 
            txtEmailVeterinario.Location = new Point(72, 103);
            txtEmailVeterinario.Margin = new Padding(4, 3, 4, 3);
            txtEmailVeterinario.Name = "txtEmailVeterinario";
            txtEmailVeterinario.Size = new Size(132, 23);
            txtEmailVeterinario.TabIndex = 5;
            // 
            // btnGrabar
            // 
            btnGrabar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnGrabar.Location = new Point(118, 25);
            btnGrabar.Margin = new Padding(4, 3, 4, 3);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(88, 48);
            btnGrabar.TabIndex = 6;
            btnGrabar.Text = "Grabar";
            btnGrabar.UseVisualStyleBackColor = true;
            btnGrabar.Click += btnGrabar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnEliminar.Location = new Point(214, 25);
            btnEliminar.Margin = new Padding(4, 3, 4, 3);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(88, 48);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvVeterinarios
            // 
            dgvVeterinarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVeterinarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVeterinarios.Location = new Point(12, 368);
            dgvVeterinarios.Margin = new Padding(4, 3, 4, 3);
            dgvVeterinarios.Name = "dgvVeterinarios";
            dgvVeterinarios.Size = new Size(681, 223);
            dgvVeterinarios.TabIndex = 8;
            dgvVeterinarios.SelectionChanged += dgvVeterinarios_SelectionChanged;
            // 
            // btnNuevo
            // 
            btnNuevo.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnNuevo.Location = new Point(6, 24);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(88, 49);
            btnNuevo.TabIndex = 9;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblTelefono.Location = new Point(228, 75);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(55, 15);
            lblTelefono.TabIndex = 14;
            lblTelefono.Text = "Telefono";
            // 
            // txtTelefonoVeterinario
            // 
            txtTelefonoVeterinario.Location = new Point(314, 70);
            txtTelefonoVeterinario.Name = "txtTelefonoVeterinario";
            txtTelefonoVeterinario.Size = new Size(133, 23);
            txtTelefonoVeterinario.TabIndex = 13;
            // 
            // txtCedulaVeterinario
            // 
            txtCedulaVeterinario.Location = new Point(72, 144);
            txtCedulaVeterinario.Name = "txtCedulaVeterinario";
            txtCedulaVeterinario.Size = new Size(134, 23);
            txtCedulaVeterinario.TabIndex = 15;
            // 
            // lblCedulaVeterinario
            // 
            lblCedulaVeterinario.AutoSize = true;
            lblCedulaVeterinario.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblCedulaVeterinario.Location = new Point(9, 144);
            lblCedulaVeterinario.Name = "lblCedulaVeterinario";
            lblCedulaVeterinario.Size = new Size(46, 15);
            lblCedulaVeterinario.TabIndex = 16;
            lblCedulaVeterinario.Text = "Cédula";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox2.Controls.Add(lblEspecialidad);
            groupBox2.Controls.Add(txtApellidoVeterinario);
            groupBox2.Controls.Add(lblDireccion);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtDireccionVeterinario);
            groupBox2.Controls.Add(lblCedulaVeterinario);
            groupBox2.Controls.Add(txtCedulaVeterinario);
            groupBox2.Controls.Add(lblTelefono);
            groupBox2.Controls.Add(txtTelefonoVeterinario);
            groupBox2.Controls.Add(txtEmailVeterinario);
            groupBox2.Controls.Add(lblEmail);
            groupBox2.Controls.Add(txtNombreVeterinario);
            groupBox2.Controls.Add(lblNombre);
            groupBox2.Controls.Add(txtIdVeterinario);
            groupBox2.Controls.Add(lblID);
            groupBox2.Controls.Add(txtPagoMensual);
            groupBox2.Controls.Add(cmbEspecialidad);
            groupBox2.Controls.Add(lblPagoMensual);
            groupBox2.Location = new Point(18, 33);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(465, 232);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos personales";
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblEspecialidad.Location = new Point(6, 181);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(78, 15);
            lblEspecialidad.TabIndex = 22;
            lblEspecialidad.Text = "Especialidad";
            // 
            // txtApellidoVeterinario
            // 
            txtApellidoVeterinario.Location = new Point(314, 41);
            txtApellidoVeterinario.Margin = new Padding(4, 3, 4, 3);
            txtApellidoVeterinario.Name = "txtApellidoVeterinario";
            txtApellidoVeterinario.Size = new Size(132, 23);
            txtApellidoVeterinario.TabIndex = 20;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblDireccion.Location = new Point(228, 106);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(59, 15);
            lblDireccion.TabIndex = 18;
            lblDireccion.Text = "Dirección";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(225, 43);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 19;
            label1.Text = "Apellidos:";
            // 
            // txtDireccionVeterinario
            // 
            txtDireccionVeterinario.Location = new Point(314, 101);
            txtDireccionVeterinario.Name = "txtDireccionVeterinario";
            txtDireccionVeterinario.Size = new Size(134, 23);
            txtDireccionVeterinario.TabIndex = 17;
            // 
            // txtPagoMensual
            // 
            txtPagoMensual.Location = new Point(314, 142);
            txtPagoMensual.Name = "txtPagoMensual";
            txtPagoMensual.Size = new Size(100, 23);
            txtPagoMensual.TabIndex = 6;
            txtPagoMensual.TextChanged += txtPagoMensual_TextChanged;
            // 
            // cmbEspecialidad
            // 
            cmbEspecialidad.FormattingEnabled = true;
            cmbEspecialidad.Location = new Point(96, 178);
            cmbEspecialidad.Name = "cmbEspecialidad";
            cmbEspecialidad.Size = new Size(200, 23);
            cmbEspecialidad.TabIndex = 5;
            cmbEspecialidad.SelectedIndexChanged += cmbEspecialidad_SelectedIndexChanged;
            // 
            // lblPagoMensual
            // 
            lblPagoMensual.AutoSize = true;
            lblPagoMensual.Location = new Point(223, 145);
            lblPagoMensual.Name = "lblPagoMensual";
            lblPagoMensual.Size = new Size(85, 15);
            lblPagoMensual.TabIndex = 16;
            lblPagoMensual.Text = "Pago Mensual:";
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox3.Controls.Add(btnNuevo);
            groupBox3.Controls.Add(btnEliminar);
            groupBox3.Controls.Add(btnGrabar);
            groupBox3.Location = new Point(12, 265);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(338, 91);
            groupBox3.TabIndex = 18;
            groupBox3.TabStop = false;
            groupBox3.Text = "Acciones";
            // 
            // lblEncabezado
            // 
            lblEncabezado.Dock = DockStyle.Top;
            lblEncabezado.Font = new Font("Arial", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblEncabezado.Location = new Point(0, 0);
            lblEncabezado.Name = "lblEncabezado";
            lblEncabezado.Size = new Size(912, 30);
            lblEncabezado.TabIndex = 0;
            lblEncabezado.Text = "Gestión de Veterinarios";
            lblEncabezado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox4
            // 
            groupBox4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox4.Controls.Add(btnLimpiarFiltros);
            groupBox4.Controls.Add(btnBuscar);
            groupBox4.Controls.Add(txtFiltro);
            groupBox4.Controls.Add(rbNombre);
            groupBox4.Controls.Add(rbEspecialidad);
            groupBox4.Controls.Add(rbCedula);
            groupBox4.Location = new Point(507, 63);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(348, 193);
            groupBox4.TabIndex = 19;
            groupBox4.TabStop = false;
            groupBox4.Text = "Filtros de búsqueda";
            // 
            // btnLimpiarFiltros
            // 
            btnLimpiarFiltros.Location = new Point(124, 134);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size = new Size(75, 48);
            btnLimpiarFiltros.TabIndex = 12;
            btnLimpiarFiltros.Text = "Limpiar filtros";
            btnLimpiarFiltros.UseVisualStyleBackColor = true;
            btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(25, 134);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 50);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtFiltro
            // 
            txtFiltro.Location = new Point(10, 105);
            txtFiltro.Name = "txtFiltro";
            txtFiltro.Size = new Size(317, 23);
            txtFiltro.TabIndex = 3;
            // 
            // rbNombre
            // 
            rbNombre.AutoSize = true;
            rbNombre.Checked = true;
            rbNombre.Location = new Point(10, 25);
            rbNombre.Name = "rbNombre";
            rbNombre.Size = new Size(69, 19);
            rbNombre.TabIndex = 0;
            rbNombre.TabStop = true;
            rbNombre.Text = "Nombre";
            rbNombre.UseVisualStyleBackColor = true;
            // 
            // rbEspecialidad
            // 
            rbEspecialidad.AutoSize = true;
            rbEspecialidad.Location = new Point(10, 50);
            rbEspecialidad.Name = "rbEspecialidad";
            rbEspecialidad.Size = new Size(90, 19);
            rbEspecialidad.TabIndex = 1;
            rbEspecialidad.Text = "Especialidad";
            rbEspecialidad.UseVisualStyleBackColor = true;
            // 
            // rbCedula
            // 
            rbCedula.AutoSize = true;
            rbCedula.Location = new Point(10, 75);
            rbCedula.Name = "rbCedula";
            rbCedula.Size = new Size(62, 19);
            rbCedula.TabIndex = 2;
            rbCedula.Text = "Cédula";
            rbCedula.UseVisualStyleBackColor = true;
            // 
            // frmVeterinario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(912, 645);
            Controls.Add(lblEncabezado);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            Controls.Add(dgvVeterinarios);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmVeterinario";
            Text = "Gestión de Veterinarios - Veterinaria";
            Load += frmVeterinario_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVeterinarios).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        private Label lblID;
        private TextBox txtIdVeterinario;
        private Label lblNombre;
        private TextBox txtNombreVeterinario;
        private Label lblEmail;
        private TextBox txtEmailVeterinario;
        private Button btnGrabar;
        private Button btnEliminar;
        private DataGridView dgvVeterinarios;
        private Button btnNuevo;
        private TextBox txtTelefonoVeterinario;
        private Label lblTelefono;
        private TextBox txtCedulaVeterinario;
        private Label lblCedulaVeterinario;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label lblEncabezado;
        private TextBox txtApellidoVeterinario;
        private Label label1;
        private Label lblDireccion;
        private TextBox txtDireccionVeterinario;
        private GroupBox groupBox4;
        private Button btnBuscar;
        private TextBox txtFiltro;
        private RadioButton rbNombre;
        private RadioButton rbEspecialidad;
        private RadioButton rbCedula;
        private Button btnLimpiarFiltros;
        private Label lblEspecialidad;
        private ComboBox cmbEspecialidad;
        private Label lblPagoMensual;
        private TextBox txtPagoMensual;

    }
}