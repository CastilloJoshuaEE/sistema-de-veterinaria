namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmBuscarMedicamento
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvMedicamentos = new DataGridView();
            btnCancelar = new Button();
            btnSeleccionar = new Button();
            txtDosis = new TextBox();
            txtDuracion = new TextBox();
            txtFrecuencia = new TextBox();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            txtPrecio = new TextBox();
            lblDosis = new Label();
            lblDuracion = new Label();
            lblFrecuencia = new Label();
            lblDescripcion = new Label();
            lblNombre = new Label();
            lblPrecio = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).BeginInit();
            SuspendLayout();
            // 
            // dgvMedicamentos
            // 
            dgvMedicamentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicamentos.Location = new Point(345, 12);
            dgvMedicamentos.Name = "dgvMedicamentos";
            dgvMedicamentos.RowTemplate.Height = 25;
            dgvMedicamentos.Size = new Size(297, 163);
            dgvMedicamentos.TabIndex = 0;
            dgvMedicamentos.CellClick += dgvMedicamentos_CellClick;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(345, 187);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.Location = new Point(499, 187);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(75, 23);
            btnSeleccionar.TabIndex = 2;
            btnSeleccionar.Text = "Seleccionar";
            btnSeleccionar.UseVisualStyleBackColor = true;
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // txtDosis
            // 
            txtDosis.Location = new Point(137, 123);
            txtDosis.Name = "txtDosis";
            txtDosis.Size = new Size(114, 23);
            txtDosis.TabIndex = 3;
            // 
            // txtDuracion
            // 
            txtDuracion.Location = new Point(137, 152);
            txtDuracion.Name = "txtDuracion";
            txtDuracion.Size = new Size(114, 23);
            txtDuracion.TabIndex = 4;
            // 
            // txtFrecuencia
            // 
            txtFrecuencia.Location = new Point(137, 186);
            txtFrecuencia.Name = "txtFrecuencia";
            txtFrecuencia.Size = new Size(114, 23);
            txtFrecuencia.TabIndex = 5;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(137, 49);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(114, 23);
            txtDescripcion.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(137, 20);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(114, 23);
            txtNombre.TabIndex = 7;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(137, 85);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(114, 23);
            txtPrecio.TabIndex = 8;
            // 
            // lblDosis
            // 
            lblDosis.AutoSize = true;
            lblDosis.Location = new Point(23, 123);
            lblDosis.Name = "lblDosis";
            lblDosis.Size = new Size(95, 15);
            lblDosis.TabIndex = 9;
            lblDosis.Text = "Dosis(Unidades):";
            // 
            // lblDuracion
            // 
            lblDuracion.AutoSize = true;
            lblDuracion.Location = new Point(23, 155);
            lblDuracion.Name = "lblDuracion";
            lblDuracion.Size = new Size(103, 15);
            lblDuracion.TabIndex = 10;
            lblDuracion.Text = "Duración(En días):";
            // 
            // lblFrecuencia
            // 
            lblFrecuencia.AutoSize = true;
            lblFrecuencia.Location = new Point(23, 194);
            lblFrecuencia.Name = "lblFrecuencia";
            lblFrecuencia.Size = new Size(104, 15);
            lblFrecuencia.TabIndex = 11;
            lblFrecuencia.Text = "Frecuencia(veces):";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(23, 57);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(72, 15);
            lblDescripcion.TabIndex = 12;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(23, 26);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 13;
            lblNombre.Text = "Nombre:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(23, 88);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 14;
            lblPrecio.Text = "Precio";
            // 
            // frmBuscarMedicamento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(678, 235);
            Controls.Add(lblPrecio);
            Controls.Add(lblNombre);
            Controls.Add(lblDescripcion);
            Controls.Add(lblFrecuencia);
            Controls.Add(lblDuracion);
            Controls.Add(lblDosis);
            Controls.Add(txtPrecio);
            Controls.Add(txtNombre);
            Controls.Add(txtDescripcion);
            Controls.Add(txtFrecuencia);
            Controls.Add(txtDuracion);
            Controls.Add(txtDosis);
            Controls.Add(btnSeleccionar);
            Controls.Add(btnCancelar);
            Controls.Add(dgvMedicamentos);
            Name = "frmBuscarMedicamento";
            Text = "Buscar medicamento";
            Load += frmBuscarMedicamento_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvMedicamentos;
        private Button btnCancelar;
        private Button btnSeleccionar;
        private TextBox txtDosis;
        private TextBox txtDuracion;
        private TextBox txtFrecuencia;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private Label lblDosis;
        private Label lblDuracion;
        private Label lblFrecuencia;
        private Label lblDescripcion;
        private Label lblNombre;
        private Label lblPrecio;
    }
}