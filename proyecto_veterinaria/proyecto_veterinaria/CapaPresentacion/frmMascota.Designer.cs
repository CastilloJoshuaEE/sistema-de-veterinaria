namespace CapaPresentacion
{
    partial class frmMascota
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
            dgvMascotas = new DataGridView();
            groupBox1 = new GroupBox();
            btnRecargarTabla = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnGrabar = new Button();
            btnNuevo = new Button();
            groupBox2 = new GroupBox();
            txtFoto = new TextBox();
            lblFoto = new Label();
            txtColor = new TextBox();
            lblColor = new Label();
            txtPeso = new TextBox();
            lblPeso = new Label();
            dtpFechaNacimiento = new DateTimePicker();
            lblFechaNacimiento = new Label();
            cmbSexo = new ComboBox();
            lblSexo = new Label();
            txtRaza = new TextBox();
            lblRaza = new Label();
            txtEspecie = new TextBox();
            lblEspecie = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            txtId = new TextBox();
            lblId = new Label();
            cmbClientes = new ComboBox();
            lblCliente = new Label();
            btnSubirFoto = new Button();
            picFoto = new PictureBox();
            groupBox3 = new GroupBox();
            txtObservaciones = new TextBox();
            lblObservaciones = new Label();
            txtEnfermedades = new TextBox();
            lblEnfermedades = new Label();
            txtAlergias = new TextBox();
            lblAlergias = new Label();
            btnGuardarFicha = new Button();
            lblEncabezado = new Label();
            txtNombreCliente = new TextBox();
            txtApellidoCliente = new TextBox();
            lblNombreDuenoMascota = new Label();
            lblApellidoDuenoMascota = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // dgvMascotas
            // 
            dgvMascotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMascotas.Location = new Point(12, 425);
            dgvMascotas.Name = "dgvMascotas";
            dgvMascotas.Size = new Size(800, 125);
            dgvMascotas.TabIndex = 0;
            dgvMascotas.SelectionChanged += dgvMascotas_SelectionChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRecargarTabla);
            groupBox1.Controls.Add(btnActualizar);
            groupBox1.Controls.Add(btnEliminar);
            groupBox1.Controls.Add(btnGrabar);
            groupBox1.Controls.Add(btnNuevo);
            groupBox1.Location = new Point(21, 347);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(607, 70);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Acciones";
            // 
            // btnRecargarTabla
            // 
            btnRecargarTabla.Location = new Point(487, 22);
            btnRecargarTabla.Name = "btnRecargarTabla";
            btnRecargarTabla.Size = new Size(100, 37);
            btnRecargarTabla.TabIndex = 5;
            btnRecargarTabla.Text = "Recargar tabla:";
            btnRecargarTabla.UseVisualStyleBackColor = true;
            btnRecargarTabla.Click += btnRecargarTabla_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnActualizar.Location = new Point(247, 29);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(100, 30);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnEliminar.Location = new Point(369, 29);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 30);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnGrabar
            // 
            btnGrabar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnGrabar.Location = new Point(124, 29);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(100, 30);
            btnGrabar.TabIndex = 1;
            btnGrabar.Text = "Grabar";
            btnGrabar.UseVisualStyleBackColor = true;
            btnGrabar.Click += btnGrabar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnNuevo.Location = new Point(9, 29);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(100, 30);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Agregar";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblApellidoDuenoMascota);
            groupBox2.Controls.Add(lblNombreDuenoMascota);
            groupBox2.Controls.Add(txtApellidoCliente);
            groupBox2.Controls.Add(txtNombreCliente);
            groupBox2.Controls.Add(txtFoto);
            groupBox2.Controls.Add(lblFoto);
            groupBox2.Controls.Add(txtColor);
            groupBox2.Controls.Add(lblColor);
            groupBox2.Controls.Add(txtPeso);
            groupBox2.Controls.Add(lblPeso);
            groupBox2.Controls.Add(dtpFechaNacimiento);
            groupBox2.Controls.Add(lblFechaNacimiento);
            groupBox2.Controls.Add(cmbSexo);
            groupBox2.Controls.Add(lblSexo);
            groupBox2.Controls.Add(txtRaza);
            groupBox2.Controls.Add(lblRaza);
            groupBox2.Controls.Add(txtEspecie);
            groupBox2.Controls.Add(lblEspecie);
            groupBox2.Controls.Add(txtNombre);
            groupBox2.Controls.Add(lblNombre);
            groupBox2.Controls.Add(txtId);
            groupBox2.Controls.Add(lblId);
            groupBox2.Controls.Add(cmbClientes);
            groupBox2.Controls.Add(lblCliente);
            groupBox2.Controls.Add(btnSubirFoto);
            groupBox2.Controls.Add(picFoto);
            groupBox2.Location = new Point(21, 28);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(516, 302);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos Generales";
            // 
            // txtFoto
            // 
            txtFoto.Location = new Point(135, 262);
            txtFoto.Name = "txtFoto";
            txtFoto.ReadOnly = true;
            txtFoto.Size = new Size(250, 23);
            txtFoto.TabIndex = 19;
            // 
            // lblFoto
            // 
            lblFoto.AutoSize = true;
            lblFoto.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblFoto.Location = new Point(19, 270);
            lblFoto.Name = "lblFoto";
            lblFoto.Size = new Size(34, 15);
            lblFoto.TabIndex = 18;
            lblFoto.Text = "Foto:";
            // 
            // txtColor
            // 
            txtColor.Location = new Point(135, 233);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(150, 23);
            txtColor.TabIndex = 17;
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblColor.Location = new Point(19, 235);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(39, 15);
            lblColor.TabIndex = 16;
            lblColor.Text = "Color:";
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(300, 166);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(80, 23);
            txtPeso.TabIndex = 15;
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblPeso.Location = new Point(256, 168);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(38, 15);
            lblPeso.TabIndex = 14;
            lblPeso.Text = "Peso:";
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(135, 197);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(120, 23);
            dtpFechaNacimiento.TabIndex = 13;
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblFechaNacimiento.Location = new Point(19, 201);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(110, 15);
            lblFechaNacimiento.TabIndex = 12;
            lblFechaNacimiento.Text = "Fecha Nacimiento:";
            // 
            // cmbSexo
            // 
            cmbSexo.FormattingEnabled = true;
            cmbSexo.Items.AddRange(new object[] { "Macho", "Hembra" });
            cmbSexo.Location = new Point(135, 166);
            cmbSexo.Name = "cmbSexo";
            cmbSexo.Size = new Size(100, 23);
            cmbSexo.TabIndex = 11;
            // 
            // lblSexo
            // 
            lblSexo.AutoSize = true;
            lblSexo.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblSexo.Location = new Point(19, 171);
            lblSexo.Name = "lblSexo";
            lblSexo.Size = new Size(38, 15);
            lblSexo.TabIndex = 10;
            lblSexo.Text = "Sexo:";
            // 
            // txtRaza
            // 
            txtRaza.Location = new Point(135, 136);
            txtRaza.Name = "txtRaza";
            txtRaza.Size = new Size(200, 23);
            txtRaza.TabIndex = 9;
            // 
            // lblRaza
            // 
            lblRaza.AutoSize = true;
            lblRaza.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblRaza.Location = new Point(19, 141);
            lblRaza.Name = "lblRaza";
            lblRaza.Size = new Size(39, 15);
            lblRaza.TabIndex = 8;
            lblRaza.Text = "Raza:";
            // 
            // txtEspecie
            // 
            txtEspecie.Location = new Point(135, 106);
            txtEspecie.Name = "txtEspecie";
            txtEspecie.Size = new Size(200, 23);
            txtEspecie.TabIndex = 7;
            // 
            // lblEspecie
            // 
            lblEspecie.AutoSize = true;
            lblEspecie.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblEspecie.Location = new Point(19, 111);
            lblEspecie.Name = "lblEspecie";
            lblEspecie.Size = new Size(54, 15);
            lblEspecie.TabIndex = 6;
            lblEspecie.Text = "Especie:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(135, 76);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(184, 23);
            txtNombre.TabIndex = 5;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblNombre.Location = new Point(19, 81);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(55, 15);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre:";
            // 
            // txtId
            // 
            txtId.Location = new Point(52, 45);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(57, 23);
            txtId.TabIndex = 3;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblId.Location = new Point(24, 50);
            lblId.Name = "lblId";
            lblId.Size = new Size(22, 15);
            lblId.TabIndex = 2;
            lblId.Text = "ID:";
            // 
            // cmbClientes
            // 
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(115, 22);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(250, 23);
            cmbClientes.TabIndex = 1;
            cmbClientes.SelectedIndexChanged += cmbClientes_SelectedIndexChanged;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblCliente.Location = new Point(26, 24);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(48, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // btnSubirFoto
            // 
            btnSubirFoto.Location = new Point(391, 137);
            btnSubirFoto.Name = "btnSubirFoto";
            btnSubirFoto.Size = new Size(100, 25);
            btnSubirFoto.TabIndex = 20;
            btnSubirFoto.Text = "Subir Foto";
            btnSubirFoto.Click += btnSubirFoto_Click;
            // 
            // picFoto
            // 
            picFoto.BorderStyle = BorderStyle.FixedSingle;
            picFoto.Location = new Point(391, 168);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(100, 124);
            picFoto.SizeMode = PictureBoxSizeMode.Zoom;
            picFoto.TabIndex = 21;
            picFoto.TabStop = false;
            picFoto.Click += picFoto_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtObservaciones);
            groupBox3.Controls.Add(lblObservaciones);
            groupBox3.Controls.Add(txtEnfermedades);
            groupBox3.Controls.Add(lblEnfermedades);
            groupBox3.Controls.Add(txtAlergias);
            groupBox3.Controls.Add(lblAlergias);
            groupBox3.Controls.Add(btnGuardarFicha);
            groupBox3.Location = new Point(590, 50);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(220, 280);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Datos médicos iniciales";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(20, 150);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(180, 80);
            txtObservaciones.TabIndex = 5;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblObservaciones.Location = new Point(20, 130);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(91, 15);
            lblObservaciones.TabIndex = 4;
            lblObservaciones.Text = "Observaciones:";
            // 
            // txtEnfermedades
            // 
            txtEnfermedades.Location = new Point(20, 90);
            txtEnfermedades.Name = "txtEnfermedades";
            txtEnfermedades.Size = new Size(180, 23);
            txtEnfermedades.TabIndex = 3;
            // 
            // lblEnfermedades
            // 
            lblEnfermedades.AutoSize = true;
            lblEnfermedades.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblEnfermedades.Location = new Point(20, 70);
            lblEnfermedades.Name = "lblEnfermedades";
            lblEnfermedades.Size = new Size(142, 15);
            lblEnfermedades.TabIndex = 2;
            lblEnfermedades.Text = "Enfermedades Crónicas:";
            // 
            // txtAlergias
            // 
            txtAlergias.Location = new Point(20, 40);
            txtAlergias.Name = "txtAlergias";
            txtAlergias.Size = new Size(180, 23);
            txtAlergias.TabIndex = 1;
            // 
            // lblAlergias
            // 
            lblAlergias.AutoSize = true;
            lblAlergias.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblAlergias.Location = new Point(20, 20);
            lblAlergias.Name = "lblAlergias";
            lblAlergias.Size = new Size(54, 15);
            lblAlergias.TabIndex = 0;
            lblAlergias.Text = "Alergias:";
            // 
            // btnGuardarFicha
            // 
            btnGuardarFicha.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarFicha.Location = new Point(60, 240);
            btnGuardarFicha.Name = "btnGuardarFicha";
            btnGuardarFicha.Size = new Size(100, 30);
            btnGuardarFicha.TabIndex = 0;
            btnGuardarFicha.Text = "Guardar";
            btnGuardarFicha.UseVisualStyleBackColor = true;
            btnGuardarFicha.Click += btnGuardarFicha_Click;
            // 
            // lblEncabezado
            // 
            lblEncabezado.AutoSize = true;
            lblEncabezado.Font = new Font("Arial", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblEncabezado.Location = new Point(12, -1);
            lblEncabezado.Name = "lblEncabezado";
            lblEncabezado.Size = new Size(225, 26);
            lblEncabezado.TabIndex = 4;
            lblEncabezado.Text = "Gestión de Mascotas";
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.Location = new Point(391, 42);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.ReadOnly = true;
            txtNombreCliente.Size = new Size(100, 23);
            txtNombreCliente.TabIndex = 22;
            // 
            // txtApellidoCliente
            // 
            txtApellidoCliente.Location = new Point(391, 92);
            txtApellidoCliente.Name = "txtApellidoCliente";
            txtApellidoCliente.ReadOnly = true;
            txtApellidoCliente.Size = new Size(100, 23);
            txtApellidoCliente.TabIndex = 23;
            // 
            // lblNombreDuenoMascota
            // 
            lblNombreDuenoMascota.AutoSize = true;
            lblNombreDuenoMascota.Location = new Point(402, 21);
            lblNombreDuenoMascota.Name = "lblNombreDuenoMascota";
            lblNombreDuenoMascota.Size = new Size(54, 15);
            lblNombreDuenoMascota.TabIndex = 24;
            lblNombreDuenoMascota.Text = "Nombre:";
            // 
            // lblApellidoDuenoMascota
            // 
            lblApellidoDuenoMascota.AutoSize = true;
            lblApellidoDuenoMascota.Location = new Point(417, 70);
            lblApellidoDuenoMascota.Name = "lblApellidoDuenoMascota";
            lblApellidoDuenoMascota.Size = new Size(54, 15);
            lblApellidoDuenoMascota.TabIndex = 25;
            lblApellidoDuenoMascota.Text = "Apellido:";
            // 
            // frmMascota
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 561);
            Controls.Add(lblEncabezado);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dgvMascotas);
            Name = "frmMascota";
            Text = "Gestión de Mascotas - Veterinaria";
            Load += frmMascota_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dgvMascotas;
        private GroupBox groupBox1;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnGrabar;
        private Button btnNuevo;
        private GroupBox groupBox2;
        private Button btnSubirFoto;
        private PictureBox picFoto;
        private TextBox txtFoto;
        private Label lblFoto;
        private TextBox txtColor;
        private Label lblColor;
        private TextBox txtPeso;
        private Label lblPeso;
        private DateTimePicker dtpFechaNacimiento;
        private Label lblFechaNacimiento;
        private ComboBox cmbSexo;
        private Label lblSexo;
        private TextBox txtRaza;
        private Label lblRaza;
        private TextBox txtEspecie;
        private Label lblEspecie;
        private TextBox txtNombre;
        private Label lblNombre;
        private TextBox txtId;
        private Label lblId;
        private ComboBox cmbClientes;
        private Label lblCliente;
        private GroupBox groupBox3;
        private TextBox txtObservaciones;
        private Label lblObservaciones;
        private TextBox txtEnfermedades;
        private Label lblEnfermedades;
        private TextBox txtAlergias;
        private Label lblAlergias;
        private Button btnGuardarFicha;
        private Label lblEncabezado;
        private Button btnRecargarTabla;
        private TextBox txtNombreCliente;
        private TextBox txtApellidoCliente;
        private Label lblApellidoDuenoMascota;
        private Label lblNombreDuenoMascota;
    }
}