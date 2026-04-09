using System;
using System.Windows.Forms;
namespace proyecto_veterinaria.CapaPresentacion { 
    partial class frmServicio : Form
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
            lblEncabezado = new Label();
            dgvServicios = new DataGridView();
            groupBox1 = new GroupBox();
            chkEstado = new CheckBox();
            txtDuracion = new TextBox();
            lblDuracion = new Label();
            txtPrecio = new TextBox();
            lblPrecio = new Label();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            txtNombreServicio = new TextBox();
            lblNombreServicio = new Label();
            txtIdServicio = new TextBox();
            lblIdServicio = new Label();
            groupBox2 = new GroupBox();
            btnRegistrarVeterinario = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            btnGrabar = new Button();
            btnNuevo = new Button();
            groupBox3 = new GroupBox();
            dgvVeterinariosAsignados = new DataGridView();
            btnQuitarVeterinario = new Button();
            groupBox4 = new GroupBox();
            dgvVeterinariosDisponibles = new DataGridView();
            btnAsignarVeterinarios = new Button();
            gbAsignacionVeterinarios = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVeterinariosAsignados).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVeterinariosDisponibles).BeginInit();
            gbAsignacionVeterinarios.SuspendLayout();
            SuspendLayout();
            // 
            // lblEncabezado
            // 
            lblEncabezado.Dock = DockStyle.Top;
            lblEncabezado.Font = new Font("Arial", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblEncabezado.Location = new Point(0, 0);
            lblEncabezado.Name = "lblEncabezado";
            lblEncabezado.Size = new Size(935, 54);
            lblEncabezado.TabIndex = 0;
            lblEncabezado.Text = "Gestión de Servicios";
            lblEncabezado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvServicios
            // 
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.AllowUserToDeleteRows = false;
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicios.Location = new Point(12, 57);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.ReadOnly = true;
            dgvServicios.Size = new Size(844, 150);
            dgvServicios.TabIndex = 1;
            dgvServicios.SelectionChanged += dgvServicios_SelectionChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkEstado);
            groupBox1.Controls.Add(txtDuracion);
            groupBox1.Controls.Add(lblDuracion);
            groupBox1.Controls.Add(txtPrecio);
            groupBox1.Controls.Add(lblPrecio);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(lblDescripcion);
            groupBox1.Controls.Add(txtNombreServicio);
            groupBox1.Controls.Add(lblNombreServicio);
            groupBox1.Controls.Add(txtIdServicio);
            groupBox1.Controls.Add(lblIdServicio);
            groupBox1.Location = new Point(12, 213);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(500, 228);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Servicio";
            // 
            // chkEstado
            // 
            chkEstado.AutoSize = true;
            chkEstado.Checked = true;
            chkEstado.CheckState = CheckState.Checked;
            chkEstado.Location = new Point(350, 30);
            chkEstado.Name = "chkEstado";
            chkEstado.Size = new Size(60, 19);
            chkEstado.TabIndex = 10;
            chkEstado.Text = "Activo";
            chkEstado.UseVisualStyleBackColor = true;
            chkEstado.CheckedChanged += chkEstado_CheckedChanged;
            // 
            // txtDuracion
            // 
            txtDuracion.Location = new Point(350, 160);
            txtDuracion.Name = "txtDuracion";
            txtDuracion.Size = new Size(100, 23);
            txtDuracion.TabIndex = 9;
            txtDuracion.KeyPress += txtDuracion_KeyPress;
            // 
            // lblDuracion
            // 
            lblDuracion.AutoSize = true;
            lblDuracion.Location = new Point(350, 140);
            lblDuracion.Name = "lblDuracion";
            lblDuracion.Size = new Size(113, 15);
            lblDuracion.TabIndex = 8;
            lblDuracion.Text = "Duración (minutos):";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(350, 110);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(100, 23);
            txtPrecio.TabIndex = 7;
            txtPrecio.TextChanged += txtPrecio_TextChanged;
            txtPrecio.KeyPress += txtPrecio_KeyPress;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(350, 90);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(43, 15);
            lblPrecio.TabIndex = 6;
            lblPrecio.Text = "Precio:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(20, 137);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(300, 80);
            txtDescripcion.TabIndex = 5;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(20, 117);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(72, 15);
            lblDescripcion.TabIndex = 4;
            lblDescripcion.Text = "Descripción:";
            // 
            // txtNombreServicio
            // 
            txtNombreServicio.Location = new Point(20, 91);
            txtNombreServicio.Name = "txtNombreServicio";
            txtNombreServicio.Size = new Size(300, 23);
            txtNombreServicio.TabIndex = 3;
            // 
            // lblNombreServicio
            // 
            lblNombreServicio.AutoSize = true;
            lblNombreServicio.Location = new Point(20, 67);
            lblNombreServicio.Name = "lblNombreServicio";
            lblNombreServicio.Size = new Size(98, 15);
            lblNombreServicio.TabIndex = 2;
            lblNombreServicio.Text = "Nombre Servicio:";
            // 
            // txtIdServicio
            // 
            txtIdServicio.Location = new Point(20, 41);
            txtIdServicio.Name = "txtIdServicio";
            txtIdServicio.ReadOnly = true;
            txtIdServicio.Size = new Size(100, 23);
            txtIdServicio.TabIndex = 1;
            // 
            // lblIdServicio
            // 
            lblIdServicio.AutoSize = true;
            lblIdServicio.Location = new Point(20, 19);
            lblIdServicio.Name = "lblIdServicio";
            lblIdServicio.Size = new Size(21, 15);
            lblIdServicio.TabIndex = 0;
            lblIdServicio.Text = "ID:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnRegistrarVeterinario);
            groupBox2.Controls.Add(btnEliminar);
            groupBox2.Controls.Add(btnCancelar);
            groupBox2.Controls.Add(btnGrabar);
            groupBox2.Controls.Add(btnNuevo);
            groupBox2.Location = new Point(518, 213);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(338, 205);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Acciones";
            // 
            // btnRegistrarVeterinario
            // 
            btnRegistrarVeterinario.Location = new Point(10, 137);
            btnRegistrarVeterinario.Name = "btnRegistrarVeterinario";
            btnRegistrarVeterinario.Size = new Size(119, 46);
            btnRegistrarVeterinario.TabIndex = 4;
            btnRegistrarVeterinario.Text = "Registrar veterinario";
            btnRegistrarVeterinario.UseVisualStyleBackColor = true;
            btnRegistrarVeterinario.Click += btnRegistrarVeterinario_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(189, 75);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 30);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(10, 82);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGrabar
            // 
            btnGrabar.Location = new Point(189, 22);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(100, 30);
            btnGrabar.TabIndex = 1;
            btnGrabar.Text = "Grabar";
            btnGrabar.Click += btnGrabar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(10, 20);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(100, 30);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo";
            btnNuevo.Click += btnNuevo_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvVeterinariosAsignados);
            groupBox3.Controls.Add(btnQuitarVeterinario);
            groupBox3.Location = new Point(16, 40);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(406, 201);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Veterinarios Asignados";
            // 
            // dgvVeterinariosAsignados
            // 
            dgvVeterinariosAsignados.AllowUserToAddRows = false;
            dgvVeterinariosAsignados.AllowUserToDeleteRows = false;
            dgvVeterinariosAsignados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVeterinariosAsignados.Location = new Point(14, 22);
            dgvVeterinariosAsignados.Name = "dgvVeterinariosAsignados";
            dgvVeterinariosAsignados.ReadOnly = true;
            dgvVeterinariosAsignados.Size = new Size(362, 126);
            dgvVeterinariosAsignados.TabIndex = 1;
            // 
            // btnQuitarVeterinario
            // 
            btnQuitarVeterinario.Location = new Point(276, 165);
            btnQuitarVeterinario.Name = "btnQuitarVeterinario";
            btnQuitarVeterinario.Size = new Size(100, 25);
            btnQuitarVeterinario.TabIndex = 0;
            btnQuitarVeterinario.Text = "Quitar";
            btnQuitarVeterinario.Click += btnQuitarVeterinario_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dgvVeterinariosDisponibles);
            groupBox4.Controls.Add(btnAsignarVeterinarios);
            groupBox4.Location = new Point(441, 40);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(445, 201);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "Veterinarios Disponibles";
            // 
            // dgvVeterinariosDisponibles
            // 
            dgvVeterinariosDisponibles.AllowUserToAddRows = false;
            dgvVeterinariosDisponibles.AllowUserToDeleteRows = false;
            dgvVeterinariosDisponibles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVeterinariosDisponibles.Location = new Point(16, 22);
            dgvVeterinariosDisponibles.Name = "dgvVeterinariosDisponibles";
            dgvVeterinariosDisponibles.ReadOnly = true;
            dgvVeterinariosDisponibles.Size = new Size(409, 128);
            dgvVeterinariosDisponibles.TabIndex = 1;
            // 
            // btnAsignarVeterinarios
            // 
            btnAsignarVeterinarios.Location = new Point(325, 165);
            btnAsignarVeterinarios.Name = "btnAsignarVeterinarios";
            btnAsignarVeterinarios.Size = new Size(100, 25);
            btnAsignarVeterinarios.TabIndex = 0;
            btnAsignarVeterinarios.Text = "Asignar";
            btnAsignarVeterinarios.Click += btnAsignarVeterinarios_Click;
            // 
            // gbAsignacionVeterinarios
            // 
            gbAsignacionVeterinarios.Controls.Add(groupBox3);
            gbAsignacionVeterinarios.Controls.Add(groupBox4);
            gbAsignacionVeterinarios.Location = new Point(12, 456);
            gbAsignacionVeterinarios.Name = "gbAsignacionVeterinarios";
            gbAsignacionVeterinarios.Size = new Size(898, 262);
            gbAsignacionVeterinarios.TabIndex = 6;
            gbAsignacionVeterinarios.TabStop = false;
            gbAsignacionVeterinarios.Text = "Asignación de Veterinarios";
            // 
            // frmServicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(935, 740);
            Controls.Add(gbAsignacionVeterinarios);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dgvServicios);
            Controls.Add(lblEncabezado);
            Name = "frmServicio";
            Text = "Gestión de Servicios - Veterinaria";
            Load += frmServicio_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVeterinariosAsignados).EndInit();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVeterinariosDisponibles).EndInit();
            gbAsignacionVeterinarios.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Label lblEncabezado;
        private DataGridView dgvServicios;
        private GroupBox groupBox1;
        private CheckBox chkEstado;
        private TextBox txtDuracion;
        private Label lblDuracion;
        private TextBox txtPrecio;
        private Label lblPrecio;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private TextBox txtNombreServicio;
        private Label lblNombreServicio;
        private TextBox txtIdServicio;
        private Label lblIdServicio;
        private GroupBox groupBox2;
        private Button btnEliminar;
        private Button btnCancelar;
        private Button btnGrabar;
        private Button btnNuevo;
        private GroupBox groupBox3;
        private DataGridView dgvVeterinariosAsignados;
        private Button btnQuitarVeterinario;
        private GroupBox groupBox4;
        private DataGridView dgvVeterinariosDisponibles;
        private Button btnAsignarVeterinarios;
        private GroupBox gbAsignacionVeterinarios;
        private Button btnRegistrarVeterinario;
    }
}