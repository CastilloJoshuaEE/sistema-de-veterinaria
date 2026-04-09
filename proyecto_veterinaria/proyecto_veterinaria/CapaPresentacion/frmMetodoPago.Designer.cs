namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmMetodoPago
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblMetodoPago;
        private ComboBox cmbMetodoPago;
        private Label lblTotal;
        private TextBox txtTotal;
        private Label lblCuentaOrigen;
        private TextBox txtCuentaOrigen;
        private Label lblCuentaDestino;
        private TextBox txtCuentaDestino;
        private Button btnAceptar;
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
            lblMetodoPago = new Label();
            cmbMetodoPago = new ComboBox();
            lblTotal = new Label();
            txtTotal = new TextBox();
            lblCuentaOrigen = new Label();
            txtCuentaOrigen = new TextBox();
            lblCuentaDestino = new Label();
            txtCuentaDestino = new TextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            txtDireccionEmpresa = new TextBox();
            lblDireccionEmpresa = new Label();
            txtNombreEmpresa = new TextBox();
            lblNombreEmpresa = new Label();
            lblEntidadBancaria = new Label();
            SuspendLayout();
            // 
            // lblMetodoPago
            // 
            lblMetodoPago.AutoSize = true;
            lblMetodoPago.Location = new Point(31, 71);
            lblMetodoPago.Name = "lblMetodoPago";
            lblMetodoPago.Size = new Size(98, 15);
            lblMetodoPago.TabIndex = 0;
            lblMetodoPago.Text = "Método de Pago:";
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoPago.FormattingEnabled = true;
            cmbMetodoPago.Location = new Point(250, 68);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.Size = new Size(206, 23);
            cmbMetodoPago.TabIndex = 1;
            cmbMetodoPago.SelectedIndexChanged += cmbMetodoPago_SelectedIndexChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblTotal.Location = new Point(28, 110);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(103, 19);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total a Pagar:";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(250, 111);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(156, 23);
            txtTotal.TabIndex = 3;
            txtTotal.TextAlign = HorizontalAlignment.Right;
            // 
            // lblCuentaOrigen
            // 
            lblCuentaOrigen.AutoSize = true;
            lblCuentaOrigen.Enabled = false;
            lblCuentaOrigen.Location = new Point(28, 155);
            lblCuentaOrigen.Name = "lblCuentaOrigen";
            lblCuentaOrigen.Size = new Size(87, 15);
            lblCuentaOrigen.TabIndex = 4;
            lblCuentaOrigen.Text = "Cuenta Origen:";
            // 
            // txtCuentaOrigen
            // 
            txtCuentaOrigen.Enabled = false;
            txtCuentaOrigen.Location = new Point(250, 152);
            txtCuentaOrigen.MaxLength = 20;
            txtCuentaOrigen.Name = "txtCuentaOrigen";
            txtCuentaOrigen.Size = new Size(156, 23);
            txtCuentaOrigen.TabIndex = 5;
            // 
            // lblCuentaDestino
            // 
            lblCuentaDestino.AutoSize = true;
            lblCuentaDestino.Enabled = false;
            lblCuentaDestino.Location = new Point(31, 185);
            lblCuentaDestino.Name = "lblCuentaDestino";
            lblCuentaDestino.Size = new Size(216, 15);
            lblCuentaDestino.TabIndex = 6;
            lblCuentaDestino.Text = "Cuenta Destino (Cuenta de la empresa):";
            // 
            // txtCuentaDestino
            // 
            txtCuentaDestino.Enabled = false;
            txtCuentaDestino.Location = new Point(250, 182);
            txtCuentaDestino.Name = "txtCuentaDestino";
            txtCuentaDestino.ReadOnly = true;
            txtCuentaDestino.Size = new Size(156, 23);
            txtCuentaDestino.TabIndex = 7;
            txtCuentaDestino.Text = "0123456789";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(146, 238);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(90, 30);
            btnAceptar.TabIndex = 8;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(246, 238);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(90, 30);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtDireccionEmpresa
            // 
            txtDireccionEmpresa.Location = new Point(250, 36);
            txtDireccionEmpresa.Name = "txtDireccionEmpresa";
            txtDireccionEmpresa.ReadOnly = true;
            txtDireccionEmpresa.Size = new Size(156, 23);
            txtDireccionEmpresa.TabIndex = 21;
            txtDireccionEmpresa.Text = "Av. America";
            // 
            // lblDireccionEmpresa
            // 
            lblDireccionEmpresa.AutoSize = true;
            lblDireccionEmpresa.Location = new Point(28, 34);
            lblDireccionEmpresa.Name = "lblDireccionEmpresa";
            lblDireccionEmpresa.Size = new Size(136, 15);
            lblDireccionEmpresa.TabIndex = 20;
            lblDireccionEmpresa.Text = "Dirección de la empresa:";
            // 
            // txtNombreEmpresa
            // 
            txtNombreEmpresa.Location = new Point(250, 7);
            txtNombreEmpresa.Name = "txtNombreEmpresa";
            txtNombreEmpresa.ReadOnly = true;
            txtNombreEmpresa.Size = new Size(156, 23);
            txtNombreEmpresa.TabIndex = 19;
            txtNombreEmpresa.Text = "Vida Animal S.A.";
            // 
            // lblNombreEmpresa
            // 
            lblNombreEmpresa.AutoSize = true;
            lblNombreEmpresa.Location = new Point(31, 5);
            lblNombreEmpresa.Name = "lblNombreEmpresa";
            lblNombreEmpresa.Size = new Size(130, 15);
            lblNombreEmpresa.TabIndex = 18;
            lblNombreEmpresa.Text = "Nombre de la empresa:";
            // 
            // lblEntidadBancaria
            // 
            lblEntidadBancaria.AutoSize = true;
            lblEntidadBancaria.Location = new Point(31, 217);
            lblEntidadBancaria.Name = "lblEntidadBancaria";
            lblEntidadBancaria.Size = new Size(302, 15);
            lblEntidadBancaria.TabIndex = 22;
            lblEntidadBancaria.Text = "Solo aceptamos transferencia hechas en Banco Pichinca";
            // 
            // frmMetodoPago
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(468, 280);
            Controls.Add(lblEntidadBancaria);
            Controls.Add(txtDireccionEmpresa);
            Controls.Add(lblDireccionEmpresa);
            Controls.Add(txtNombreEmpresa);
            Controls.Add(lblNombreEmpresa);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(txtCuentaDestino);
            Controls.Add(lblCuentaDestino);
            Controls.Add(txtCuentaOrigen);
            Controls.Add(lblCuentaOrigen);
            Controls.Add(txtTotal);
            Controls.Add(lblTotal);
            Controls.Add(cmbMetodoPago);
            Controls.Add(lblMetodoPago);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMetodoPago";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Seleccionar Método de Pago";
            Load += frmMetodoPago_Load;
            ResumeLayout(false);
            PerformLayout();
        }
        private TextBox txtDireccionEmpresa;
        private Label lblDireccionEmpresa;
        private TextBox txtNombreEmpresa;
        private Label lblNombreEmpresa;
        private Label lblEntidadBancaria;
    }
}