namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmDetalleFactura
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxCliente;
        private System.Windows.Forms.Label lblCliente, lblCedula, lblTelefono, lblDireccion, lblEmail;
        private System.Windows.Forms.TextBox txtCliente, txtCedula, txtTelefono, txtDireccion, txtEmail;

        private System.Windows.Forms.GroupBox groupBoxFactura;
        private System.Windows.Forms.Label lblNumero, lblFecha, lblSubtotal, lblIVA, lblTotal, lblEstado, lblMetodo;
        private System.Windows.Forms.TextBox txtNumeroFactura, txtFecha, txtSubtotal, txtIVA, txtTotal, txtEstado, txtMetodoPago;

        private System.Windows.Forms.GroupBox groupBoxServicios, groupBoxMascotas, groupBoxMedicamentos, groupBoxInstrumentos;
        private System.Windows.Forms.DataGridView dgvServicios, dgvMascotas, dgvMedicamentos, dgvInstrumentos, dgvVacunas;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBoxCliente = new GroupBox();
            lblCliente = new Label();
            txtCliente = new TextBox();
            lblCedula = new Label();
            txtCedula = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            groupBoxFactura = new GroupBox();
            txtDireccionEmpresa = new TextBox();
            lblDireccionEmpresa = new Label();
            txtNombreEmpresa = new TextBox();
            lblNombreEmpresa = new Label();
            lblNumero = new Label();
            txtNumeroFactura = new TextBox();
            lblFecha = new Label();
            txtFecha = new TextBox();
            lblSubtotal = new Label();
            txtSubtotal = new TextBox();
            lblIVA = new Label();
            txtIVA = new TextBox();
            lblTotal = new Label();
            txtTotal = new TextBox();
            lblEstado = new Label();
            txtEstado = new TextBox();
            lblMetodo = new Label();
            txtMetodoPago = new TextBox();
            groupBoxServicios = new GroupBox();
            dgvServicios = new DataGridView();
            groupBoxMascotas = new GroupBox();
            dgvMascotas = new DataGridView();
            groupBoxMedicamentos = new GroupBox();
            dgvMedicamentos = new DataGridView();
            groupBoxInstrumentos = new GroupBox();
            dgvInstrumentos = new DataGridView();
            dgvVacunas = new DataGridView();
            lblVacuna = new Label();
            groupBoxCliente.SuspendLayout();
            groupBoxFactura.SuspendLayout();
            groupBoxServicios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            groupBoxMascotas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).BeginInit();
            groupBoxMedicamentos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).BeginInit();
            groupBoxInstrumentos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInstrumentos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVacunas).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCliente
            // 
            groupBoxCliente.Controls.Add(lblCliente);
            groupBoxCliente.Controls.Add(txtCliente);
            groupBoxCliente.Controls.Add(lblCedula);
            groupBoxCliente.Controls.Add(txtCedula);
            groupBoxCliente.Controls.Add(lblTelefono);
            groupBoxCliente.Controls.Add(txtTelefono);
            groupBoxCliente.Controls.Add(lblDireccion);
            groupBoxCliente.Controls.Add(txtDireccion);
            groupBoxCliente.Controls.Add(lblEmail);
            groupBoxCliente.Controls.Add(txtEmail);
            groupBoxCliente.Location = new Point(12, 12);
            groupBoxCliente.Name = "groupBoxCliente";
            groupBoxCliente.Size = new Size(380, 160);
            groupBoxCliente.TabIndex = 0;
            groupBoxCliente.TabStop = false;
            groupBoxCliente.Text = "Datos del Cliente";
            // 
            // lblCliente
            // 
            lblCliente.Location = new Point(12, 25);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(100, 23);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(184, 13);
            txtCliente.Name = "txtCliente";
            txtCliente.ReadOnly = true;
            txtCliente.Size = new Size(100, 23);
            txtCliente.TabIndex = 1;
            // 
            // lblCedula
            // 
            lblCedula.Location = new Point(12, 55);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(100, 23);
            lblCedula.TabIndex = 2;
            lblCedula.Text = "Cédula:";
            // 
            // txtCedula
            // 
            txtCedula.Location = new Point(184, 43);
            txtCedula.Name = "txtCedula";
            txtCedula.ReadOnly = true;
            txtCedula.Size = new Size(100, 23);
            txtCedula.TabIndex = 3;
            // 
            // lblTelefono
            // 
            lblTelefono.Location = new Point(12, 85);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(100, 23);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(184, 73);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.ReadOnly = true;
            txtTelefono.Size = new Size(100, 23);
            txtTelefono.TabIndex = 5;
            // 
            // lblDireccion
            // 
            lblDireccion.Location = new Point(12, 115);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(100, 23);
            lblDireccion.TabIndex = 6;
            lblDireccion.Text = "Dirección:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(184, 103);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.ReadOnly = true;
            txtDireccion.Size = new Size(100, 23);
            txtDireccion.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.Location = new Point(12, 145);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(100, 23);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(184, 133);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 9;
            // 
            // groupBoxFactura
            // 
            groupBoxFactura.Controls.Add(txtDireccionEmpresa);
            groupBoxFactura.Controls.Add(lblDireccionEmpresa);
            groupBoxFactura.Controls.Add(txtNombreEmpresa);
            groupBoxFactura.Controls.Add(lblNombreEmpresa);
            groupBoxFactura.Controls.Add(lblNumero);
            groupBoxFactura.Controls.Add(txtNumeroFactura);
            groupBoxFactura.Controls.Add(lblFecha);
            groupBoxFactura.Controls.Add(txtFecha);
            groupBoxFactura.Controls.Add(lblSubtotal);
            groupBoxFactura.Controls.Add(txtSubtotal);
            groupBoxFactura.Controls.Add(lblIVA);
            groupBoxFactura.Controls.Add(txtIVA);
            groupBoxFactura.Controls.Add(lblTotal);
            groupBoxFactura.Controls.Add(txtTotal);
            groupBoxFactura.Controls.Add(lblEstado);
            groupBoxFactura.Controls.Add(txtEstado);
            groupBoxFactura.Controls.Add(lblMetodo);
            groupBoxFactura.Controls.Add(txtMetodoPago);
            groupBoxFactura.Location = new Point(410, 12);
            groupBoxFactura.Name = "groupBoxFactura";
            groupBoxFactura.Size = new Size(508, 168);
            groupBoxFactura.TabIndex = 1;
            groupBoxFactura.TabStop = false;
            groupBoxFactura.Text = "Datos de Factura";
            // 
            // txtDireccionEmpresa
            // 
            txtDireccionEmpresa.Location = new Point(378, 119);
            txtDireccionEmpresa.Name = "txtDireccionEmpresa";
            txtDireccionEmpresa.ReadOnly = true;
            txtDireccionEmpresa.Size = new Size(121, 23);
            txtDireccionEmpresa.TabIndex = 17;
            txtDireccionEmpresa.Text = "Av. America";
            // 
            // lblDireccionEmpresa
            // 
            lblDireccionEmpresa.AutoSize = true;
            lblDireccionEmpresa.Location = new Point(236, 122);
            lblDireccionEmpresa.Name = "lblDireccionEmpresa";
            lblDireccionEmpresa.Size = new Size(136, 15);
            lblDireccionEmpresa.TabIndex = 16;
            lblDireccionEmpresa.Text = "Dirección de la empresa:";
            // 
            // txtNombreEmpresa
            // 
            txtNombreEmpresa.Location = new Point(373, 90);
            txtNombreEmpresa.Name = "txtNombreEmpresa";
            txtNombreEmpresa.ReadOnly = true;
            txtNombreEmpresa.Size = new Size(121, 23);
            txtNombreEmpresa.TabIndex = 15;
            txtNombreEmpresa.Text = "Vida Animal S.A.";
            // 
            // lblNombreEmpresa
            // 
            lblNombreEmpresa.AutoSize = true;
            lblNombreEmpresa.Location = new Point(239, 93);
            lblNombreEmpresa.Name = "lblNombreEmpresa";
            lblNombreEmpresa.Size = new Size(130, 15);
            lblNombreEmpresa.TabIndex = 14;
            lblNombreEmpresa.Text = "Nombre de la empresa:";
            // 
            // lblNumero
            // 
            lblNumero.Location = new Point(12, 25);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(73, 23);
            lblNumero.TabIndex = 0;
            lblNumero.Text = "Factura #:";
            // 
            // txtNumeroFactura
            // 
            txtNumeroFactura.Location = new Point(91, 22);
            txtNumeroFactura.Name = "txtNumeroFactura";
            txtNumeroFactura.ReadOnly = true;
            txtNumeroFactura.Size = new Size(130, 23);
            txtNumeroFactura.TabIndex = 1;
            // 
            // lblFecha
            // 
            lblFecha.Location = new Point(12, 55);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(59, 23);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha:";
            // 
            // txtFecha
            // 
            txtFecha.Location = new Point(91, 52);
            txtFecha.Name = "txtFecha";
            txtFecha.ReadOnly = true;
            txtFecha.Size = new Size(130, 23);
            txtFecha.TabIndex = 3;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Location = new Point(12, 85);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(59, 23);
            lblSubtotal.TabIndex = 4;
            lblSubtotal.Text = "Subtotal:";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(91, 82);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.ReadOnly = true;
            txtSubtotal.Size = new Size(130, 23);
            txtSubtotal.TabIndex = 5;
            // 
            // lblIVA
            // 
            lblIVA.Location = new Point(12, 115);
            lblIVA.Name = "lblIVA";
            lblIVA.Size = new Size(59, 23);
            lblIVA.TabIndex = 6;
            lblIVA.Text = "IVA:";
            // 
            // txtIVA
            // 
            txtIVA.Location = new Point(91, 112);
            txtIVA.Name = "txtIVA";
            txtIVA.ReadOnly = true;
            txtIVA.Size = new Size(130, 23);
            txtIVA.TabIndex = 7;
            // 
            // lblTotal
            // 
            lblTotal.Location = new Point(12, 145);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(59, 17);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "Total:";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(91, 139);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(130, 23);
            txtTotal.TabIndex = 9;
            // 
            // lblEstado
            // 
            lblEstado.Location = new Point(239, 28);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(100, 23);
            lblEstado.TabIndex = 10;
            lblEstado.Text = "Estado:";
            // 
            // txtEstado
            // 
            txtEstado.Location = new Point(350, 25);
            txtEstado.Name = "txtEstado";
            txtEstado.ReadOnly = true;
            txtEstado.Size = new Size(144, 23);
            txtEstado.TabIndex = 11;
            // 
            // lblMetodo
            // 
            lblMetodo.Location = new Point(239, 58);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(100, 23);
            lblMetodo.TabIndex = 12;
            lblMetodo.Text = "Método de pago:";
            // 
            // txtMetodoPago
            // 
            txtMetodoPago.Location = new Point(350, 55);
            txtMetodoPago.Name = "txtMetodoPago";
            txtMetodoPago.ReadOnly = true;
            txtMetodoPago.Size = new Size(144, 23);
            txtMetodoPago.TabIndex = 13;
            txtMetodoPago.TextChanged += txtMetodoPago_TextChanged;
            // 
            // groupBoxServicios
            // 
            groupBoxServicios.Controls.Add(dgvServicios);
            groupBoxServicios.Location = new Point(12, 185);
            groupBoxServicios.Name = "groupBoxServicios";
            groupBoxServicios.Size = new Size(900, 120);
            groupBoxServicios.TabIndex = 2;
            groupBoxServicios.TabStop = false;
            groupBoxServicios.Text = "Servicios";
            // 
            // dgvServicios
            // 
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.Dock = DockStyle.Fill;
            dgvServicios.Location = new Point(3, 19);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.ReadOnly = true;
            dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicios.Size = new Size(894, 98);
            dgvServicios.TabIndex = 0;
            // 
            // groupBoxMascotas
            // 
            groupBoxMascotas.Controls.Add(dgvMascotas);
            groupBoxMascotas.Location = new Point(12, 315);
            groupBoxMascotas.Name = "groupBoxMascotas";
            groupBoxMascotas.Size = new Size(900, 120);
            groupBoxMascotas.TabIndex = 3;
            groupBoxMascotas.TabStop = false;
            groupBoxMascotas.Text = "Mascotas Atendidas";
            // 
            // dgvMascotas
            // 
            dgvMascotas.AllowUserToAddRows = false;
            dgvMascotas.Dock = DockStyle.Fill;
            dgvMascotas.Location = new Point(3, 19);
            dgvMascotas.Name = "dgvMascotas";
            dgvMascotas.ReadOnly = true;
            dgvMascotas.Size = new Size(894, 98);
            dgvMascotas.TabIndex = 0;
            // 
            // groupBoxMedicamentos
            // 
            groupBoxMedicamentos.Controls.Add(dgvMedicamentos);
            groupBoxMedicamentos.Location = new Point(12, 445);
            groupBoxMedicamentos.Name = "groupBoxMedicamentos";
            groupBoxMedicamentos.Size = new Size(900, 120);
            groupBoxMedicamentos.TabIndex = 4;
            groupBoxMedicamentos.TabStop = false;
            groupBoxMedicamentos.Text = "Medicamentos";
            // 
            // dgvMedicamentos
            // 
            dgvMedicamentos.AllowUserToAddRows = false;
            dgvMedicamentos.Dock = DockStyle.Fill;
            dgvMedicamentos.Location = new Point(3, 19);
            dgvMedicamentos.Name = "dgvMedicamentos";
            dgvMedicamentos.ReadOnly = true;
            dgvMedicamentos.Size = new Size(894, 98);
            dgvMedicamentos.TabIndex = 0;
            // 
            // groupBoxInstrumentos
            // 
            groupBoxInstrumentos.Controls.Add(dgvInstrumentos);
            groupBoxInstrumentos.Location = new Point(12, 575);
            groupBoxInstrumentos.Name = "groupBoxInstrumentos";
            groupBoxInstrumentos.Size = new Size(483, 120);
            groupBoxInstrumentos.TabIndex = 5;
            groupBoxInstrumentos.TabStop = false;
            groupBoxInstrumentos.Text = "Instrumentos";
            // 
            // dgvInstrumentos
            // 
            dgvInstrumentos.AllowUserToAddRows = false;
            dgvInstrumentos.Dock = DockStyle.Fill;
            dgvInstrumentos.Location = new Point(3, 19);
            dgvInstrumentos.Name = "dgvInstrumentos";
            dgvInstrumentos.ReadOnly = true;
            dgvInstrumentos.Size = new Size(477, 98);
            dgvInstrumentos.TabIndex = 0;
            // 
            // dgvVacunas
            // 
            dgvVacunas.Location = new Point(519, 594);
            dgvVacunas.Name = "dgvVacunas";
            dgvVacunas.Size = new Size(390, 102);
            dgvVacunas.TabIndex = 0;
            // 
            // lblVacuna
            // 
            lblVacuna.AutoSize = true;
            lblVacuna.Location = new Point(599, 573);
            lblVacuna.Name = "lblVacuna";
            lblVacuna.Size = new Size(191, 15);
            lblVacuna.TabIndex = 6;
            lblVacuna.Text = "Vacunas aplicadas por el momento";
            // 
            // frmDetalleFactura
            // 
            ClientSize = new Size(930, 720);
            Controls.Add(lblVacuna);
            Controls.Add(groupBoxCliente);
            Controls.Add(dgvVacunas);
            Controls.Add(groupBoxFactura);
            Controls.Add(groupBoxServicios);
            Controls.Add(groupBoxMascotas);
            Controls.Add(groupBoxMedicamentos);
            Controls.Add(groupBoxInstrumentos);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "frmDetalleFactura";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Detalle de Factura";
            Load += frmDetalleFactura_Load;
            groupBoxCliente.ResumeLayout(false);
            groupBoxCliente.PerformLayout();
            groupBoxFactura.ResumeLayout(false);
            groupBoxFactura.PerformLayout();
            groupBoxServicios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            groupBoxMascotas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).EndInit();
            groupBoxMedicamentos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).EndInit();
            groupBoxInstrumentos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInstrumentos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVacunas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private TextBox txtDireccionEmpresa;
        private Label lblDireccionEmpresa;
        private TextBox txtNombreEmpresa;
        private Label lblNombreEmpresa;
        private Label lblVacuna;
    }
}
