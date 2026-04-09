using System;
using System.Windows.Forms;

namespace CapaPresentacion
{
    partial class frmCliente : Form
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
            txtIdCliente = new TextBox();
            lblNombre = new Label();
            txtNombreCliente = new TextBox();
            lblEmail = new Label();
            txtEmailCliente = new TextBox();
            btnGrabar = new Button();
            btnEliminar = new Button();
            dgvClientes = new DataGridView();
            btnNuevo = new Button();
            cmbClientes = new ComboBox();
            lblTelefono = new Label();
            txtTelefonoCliente = new TextBox();
            txtCedulaCliente = new TextBox();
            lblCedulaCliente = new Label();
            groupBox2 = new GroupBox();
            txtApellidoCliente = new TextBox();
            lblDireccion = new Label();
            label1 = new Label();
            txtDireccionCliente = new TextBox();
            groupBox3 = new GroupBox();
            btnRegistrarMascota = new Button();
            lblEncabezado = new Label();
            lblFiltroNombre = new Label();
            txtFiltroNombre = new TextBox();
            lblFiltroMascota = new Label();
            txtFiltroMascota = new TextBox();
            btnBuscar = new Button();
            dgvMascotas = new DataGridView();
            groupBox4 = new GroupBox();
            btnLimpiarFiltros = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).BeginInit();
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
            // txtIdCliente
            // 
            txtIdCliente.Location = new Point(72, 35);
            txtIdCliente.Margin = new Padding(4, 3, 4, 3);
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.ReadOnly = true;
            txtIdCliente.Size = new Size(132, 23);
            txtIdCliente.TabIndex = 1;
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
            // txtNombreCliente
            // 
            txtNombreCliente.Location = new Point(72, 67);
            txtNombreCliente.Margin = new Padding(4, 3, 4, 3);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(132, 23);
            txtNombreCliente.TabIndex = 3;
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
            // txtEmailCliente
            // 
            txtEmailCliente.Location = new Point(72, 103);
            txtEmailCliente.Margin = new Padding(4, 3, 4, 3);
            txtEmailCliente.Name = "txtEmailCliente";
            txtEmailCliente.Size = new Size(132, 23);
            txtEmailCliente.TabIndex = 5;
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
            // dgvClientes
            // 
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(12, 368);
            dgvClientes.Margin = new Padding(4, 3, 4, 3);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(681, 223);
            dgvClientes.TabIndex = 8;
            dgvClientes.SelectionChanged += dgvClientes_SelectionChanged;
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
            // cmbClientes
            // 
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(244, 22);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(122, 23);
            cmbClientes.TabIndex = 10;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblTelefono.Location = new Point(214, 105);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(55, 15);
            lblTelefono.TabIndex = 14;
            lblTelefono.Text = "Telefono";
            // 
            // txtTelefonoCliente
            // 
            txtTelefonoCliente.Location = new Point(275, 103);
            txtTelefonoCliente.Name = "txtTelefonoCliente";
            txtTelefonoCliente.Size = new Size(133, 23);
            txtTelefonoCliente.TabIndex = 13;
            // 
            // txtCedulaCliente
            // 
            txtCedulaCliente.Location = new Point(72, 144);
            txtCedulaCliente.Name = "txtCedulaCliente";
            txtCedulaCliente.Size = new Size(134, 23);
            txtCedulaCliente.TabIndex = 15;
            // 
            // lblCedulaCliente
            // 
            lblCedulaCliente.AutoSize = true;
            lblCedulaCliente.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblCedulaCliente.Location = new Point(9, 144);
            lblCedulaCliente.Name = "lblCedulaCliente";
            lblCedulaCliente.Size = new Size(46, 15);
            lblCedulaCliente.TabIndex = 16;
            lblCedulaCliente.Text = "Cédula";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox2.Controls.Add(txtApellidoCliente);
            groupBox2.Controls.Add(lblDireccion);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtDireccionCliente);
            groupBox2.Controls.Add(lblCedulaCliente);
            groupBox2.Controls.Add(txtCedulaCliente);
            groupBox2.Controls.Add(lblTelefono);
            groupBox2.Controls.Add(txtTelefonoCliente);
            groupBox2.Controls.Add(txtEmailCliente);
            groupBox2.Controls.Add(lblEmail);
            groupBox2.Controls.Add(txtNombreCliente);
            groupBox2.Controls.Add(lblNombre);
            groupBox2.Controls.Add(txtIdCliente);
            groupBox2.Controls.Add(lblID);
            groupBox2.Location = new Point(12, 57);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(414, 202);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos personales";
            // 
            // txtApellidoCliente
            // 
            txtApellidoCliente.Location = new Point(275, 68);
            txtApellidoCliente.Margin = new Padding(4, 3, 4, 3);
            txtApellidoCliente.Name = "txtApellidoCliente";
            txtApellidoCliente.Size = new Size(132, 23);
            txtApellidoCliente.TabIndex = 20;
            txtApellidoCliente.TextChanged += txtApellidoCliente_TextChanged;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblDireccion.Location = new Point(213, 146);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(59, 15);
            lblDireccion.TabIndex = 18;
            lblDireccion.Text = "Dirección";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(214, 69);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 19;
            label1.Text = "Apellidos:";
            // 
            // txtDireccionCliente
            // 
            txtDireccionCliente.Location = new Point(275, 146);
            txtDireccionCliente.Name = "txtDireccionCliente";
            txtDireccionCliente.Size = new Size(134, 23);
            txtDireccionCliente.TabIndex = 17;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox3.Controls.Add(btnRegistrarMascota);
            groupBox3.Controls.Add(btnNuevo);
            groupBox3.Controls.Add(btnEliminar);
            groupBox3.Controls.Add(btnGrabar);
            groupBox3.Location = new Point(12, 265);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(408, 91);
            groupBox3.TabIndex = 18;
            groupBox3.TabStop = false;
            groupBox3.Text = "Acciones";
            // 
            // btnRegistrarMascota
            // 
            btnRegistrarMascota.Location = new Point(321, 22);
            btnRegistrarMascota.Name = "btnRegistrarMascota";
            btnRegistrarMascota.Size = new Size(75, 51);
            btnRegistrarMascota.TabIndex = 10;
            btnRegistrarMascota.Text = "Registrar mascota";
            btnRegistrarMascota.UseVisualStyleBackColor = true;
            btnRegistrarMascota.Click += btnRegistrarMascota_Click;
            // 
            // lblEncabezado
            // 
            lblEncabezado.Dock = DockStyle.Top;
            lblEncabezado.Font = new Font("Arial", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblEncabezado.Location = new Point(0, 0);
            lblEncabezado.Name = "lblEncabezado";
            lblEncabezado.Size = new Size(912, 54);
            lblEncabezado.TabIndex = 0;
            lblEncabezado.Text = "Gestión de Clientes (Dueños de Mascotas)";
            lblEncabezado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFiltroNombre
            // 
            lblFiltroNombre.AutoSize = true;
            lblFiltroNombre.Location = new Point(10, 60);
            lblFiltroNombre.Name = "lblFiltroNombre";
            lblFiltroNombre.Size = new Size(165, 15);
            lblFiltroNombre.TabIndex = 0;
            lblFiltroNombre.Text = "Buscar por nombre del cliente";
            // 
            // txtFiltroNombre
            // 
            txtFiltroNombre.Location = new Point(244, 57);
            txtFiltroNombre.Name = "txtFiltroNombre";
            txtFiltroNombre.Size = new Size(122, 23);
            txtFiltroNombre.TabIndex = 1;
            // 
            // lblFiltroMascota
            // 
            lblFiltroMascota.AutoSize = true;
            lblFiltroMascota.Location = new Point(10, 89);
            lblFiltroMascota.Name = "lblFiltroMascota";
            lblFiltroMascota.Size = new Size(236, 15);
            lblFiltroMascota.TabIndex = 2;
            lblFiltroMascota.Text = "Buscar propietario por nombre de mascota:";
            // 
            // txtFiltroMascota
            // 
            txtFiltroMascota.Location = new Point(244, 86);
            txtFiltroMascota.Name = "txtFiltroMascota";
            txtFiltroMascota.Size = new Size(122, 23);
            txtFiltroMascota.TabIndex = 3;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(372, 12);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 50);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvMascotas
            // 
            dgvMascotas.AllowUserToAddRows = false;
            dgvMascotas.AllowUserToDeleteRows = false;
            dgvMascotas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMascotas.Enabled = false;
            dgvMascotas.Location = new Point(10, 116);
            dgvMascotas.Name = "dgvMascotas";
            dgvMascotas.ReadOnly = true;
            dgvMascotas.Size = new Size(447, 144);
            dgvMascotas.TabIndex = 5;
            // 
            // groupBox4
            // 
            groupBox4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox4.Controls.Add(btnLimpiarFiltros);
            groupBox4.Controls.Add(label2);
            groupBox4.Controls.Add(cmbClientes);
            groupBox4.Controls.Add(lblFiltroNombre);
            groupBox4.Controls.Add(txtFiltroNombre);
            groupBox4.Controls.Add(lblFiltroMascota);
            groupBox4.Controls.Add(txtFiltroMascota);
            groupBox4.Controls.Add(btnBuscar);
            groupBox4.Controls.Add(dgvMascotas);
            groupBox4.Location = new Point(432, 57);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(468, 281);
            groupBox4.TabIndex = 19;
            groupBox4.TabStop = false;
            groupBox4.Text = "Filtros de búsqueda";
            groupBox4.Enter += groupBox4_Enter;
            // 
            // btnLimpiarFiltros
            // 
            btnLimpiarFiltros.Location = new Point(372, 62);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size = new Size(75, 48);
            btnLimpiarFiltros.TabIndex = 12;
            btnLimpiarFiltros.Text = "Limpiar filtros";
            btnLimpiarFiltros.UseVisualStyleBackColor = true;
            btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 25);
            label2.Name = "label2";
            label2.Size = new Size(214, 15);
            label2.TabIndex = 11;
            label2.Text = "Buscar mascotas por cédula del cliente:";
            // 
            // frmCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(912, 645);
            Controls.Add(lblEncabezado);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            Controls.Add(dgvClientes);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmCliente";
            Text = "Gestión de Clientes - Veterinaria";
            Load += frmCliente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        private Label lblID;
        private TextBox txtIdCliente;
        private Label lblNombre;
        private TextBox txtNombreCliente;
        private Label lblEmail;
        private TextBox txtEmailCliente;
        private Button btnGrabar;
        private Button btnEliminar;
        private DataGridView dgvClientes;
        private Button btnNuevo;
        private ComboBox cmbClientes;
        private TextBox txtTelefonoCliente;
        private Label lblTelefono;
        private TextBox txtCedulaCliente;
        private Label lblCedulaCliente;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label lblEncabezado;
        private Label lblDireccion;
        private TextBox txtDireccionCliente;
        private TextBox txtApellidoCliente;
        private Label label1;
        private Label lblFiltroNombre;
        private TextBox txtFiltroNombre;
        private Label lblFiltroMascota;
        private TextBox txtFiltroMascota;
        private Button btnBuscar;
        private DataGridView dgvMascotas;
        private GroupBox groupBox4;
        private Label label2;
        private Button btnRegistrarMascota;
        private Button btnLimpiarFiltros;
    }
}