namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmFactura
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.DataGridView dgvFacturas;
        private System.Windows.Forms.Button btnDetalleFactura;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            dgvFacturas = new DataGridView();
            btnDetalleFactura = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitulo.Location = new Point(20, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(241, 21);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Facturas del Cliente: [CEDULA]";
            // 
            // dgvFacturas
            // 
            dgvFacturas.AllowUserToAddRows = false;
            dgvFacturas.AllowUserToDeleteRows = false;
            dgvFacturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.Location = new Point(20, 33);
            dgvFacturas.MultiSelect = false;
            dgvFacturas.Name = "dgvFacturas";
            dgvFacturas.ReadOnly = true;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacturas.Size = new Size(760, 233);
            dgvFacturas.TabIndex = 1;
            dgvFacturas.SelectionChanged += dgvFacturas_SelectionChanged;
            // 
            // btnDetalleFactura
            // 
            btnDetalleFactura.Location = new Point(640, 289);
            btnDetalleFactura.Name = "btnDetalleFactura";
            btnDetalleFactura.Size = new Size(140, 30);
            btnDetalleFactura.TabIndex = 2;
            btnDetalleFactura.Text = "Ver Detalle Factura";
            btnDetalleFactura.UseVisualStyleBackColor = true;
            btnDetalleFactura.Click += btnDetalleFactura_Click;
            // 
            // frmFactura
            // 
            ClientSize = new Size(800, 329);
            Controls.Add(btnDetalleFactura);
            Controls.Add(dgvFacturas);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "frmFactura";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Listado de Facturas";
            Load += frmFactura_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
