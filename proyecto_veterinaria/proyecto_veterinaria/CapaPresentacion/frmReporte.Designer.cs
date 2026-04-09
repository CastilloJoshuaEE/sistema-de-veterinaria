namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmReporte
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
            dgvReportes = new DataGridView();
            dtpFechaInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            btnCargar = new Button();
            lblTitulo = new Label();
            dgvConfiguraciones = new DataGridView();
            btnNuevoRecordatorio = new Button();
            btnEditarRecordatorio = new Button();
            btnEliminarRecordatorio = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvConfiguraciones).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvReportes
            // 
            dgvReportes.AllowUserToAddRows = false;
            dgvReportes.AllowUserToDeleteRows = false;
            dgvReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportes.Dock = DockStyle.Fill;
            dgvReportes.Location = new Point(4, 3);
            dgvReportes.Margin = new Padding(4, 3, 4, 3);
            dgvReportes.Name = "dgvReportes";
            dgvReportes.ReadOnly = true;
            dgvReportes.Size = new Size(1124, 370);
            dgvReportes.TabIndex = 0;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(14, 44);
            dtpFechaInicio.Margin = new Padding(4, 3, 4, 3);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(139, 23);
            dtpFechaInicio.TabIndex = 1;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(161, 44);
            dtpFechaFin.Margin = new Padding(4, 3, 4, 3);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(139, 23);
            dtpFechaFin.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 25);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 3;
            label1.Text = "Fecha inicio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(158, 25);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 4;
            label2.Text = "Fecha fin";
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(308, 42);
            btnCargar.Margin = new Padding(4, 3, 4, 3);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(88, 27);
            btnCargar.TabIndex = 5;
            btnCargar.Text = "Cargar";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitulo.Location = new Point(14, 72);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(217, 20);
            lblTitulo.TabIndex = 6;
            lblTitulo.Text = "Reporte de Recordatorios";
            // 
            // dgvConfiguraciones
            // 
            dgvConfiguraciones.AllowUserToAddRows = false;
            dgvConfiguraciones.AllowUserToDeleteRows = false;
            dgvConfiguraciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConfiguraciones.Dock = DockStyle.Fill;
            dgvConfiguraciones.Location = new Point(4, 3);
            dgvConfiguraciones.Margin = new Padding(4, 3, 4, 3);
            dgvConfiguraciones.Name = "dgvConfiguraciones";
            dgvConfiguraciones.ReadOnly = true;
            dgvConfiguraciones.Size = new Size(1124, 370);
            dgvConfiguraciones.TabIndex = 7;
            // 
            // btnNuevoRecordatorio
            // 
            btnNuevoRecordatorio.Location = new Point(402, 42);
            btnNuevoRecordatorio.Margin = new Padding(4, 3, 4, 3);
            btnNuevoRecordatorio.Name = "btnNuevoRecordatorio";
            btnNuevoRecordatorio.Size = new Size(140, 27);
            btnNuevoRecordatorio.TabIndex = 9;
            btnNuevoRecordatorio.Text = "Nuevo Recordatorio";
            btnNuevoRecordatorio.UseVisualStyleBackColor = true;
            btnNuevoRecordatorio.Click += btnNuevoRecordatorio_Click;
            // 
            // btnEditarRecordatorio
            // 
            btnEditarRecordatorio.Location = new Point(550, 42);
            btnEditarRecordatorio.Margin = new Padding(4, 3, 4, 3);
            btnEditarRecordatorio.Name = "btnEditarRecordatorio";
            btnEditarRecordatorio.Size = new Size(140, 27);
            btnEditarRecordatorio.TabIndex = 10;
            btnEditarRecordatorio.Text = "Editar Recordatorio";
            btnEditarRecordatorio.UseVisualStyleBackColor = true;
            btnEditarRecordatorio.Click += btnEditarRecordatorio_Click;
            // 
            // btnEliminarRecordatorio
            // 
            btnEliminarRecordatorio.Location = new Point(696, 42);
            btnEliminarRecordatorio.Margin = new Padding(4, 3, 4, 3);
            btnEliminarRecordatorio.Name = "btnEliminarRecordatorio";
            btnEliminarRecordatorio.Size = new Size(140, 27);
            btnEliminarRecordatorio.TabIndex = 11;
            btnEliminarRecordatorio.Text = "Eliminar Recordatorio";
            btnEliminarRecordatorio.UseVisualStyleBackColor = true;
            btnEliminarRecordatorio.Click += btnEliminarRecordatorio_Click;
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(14, 98);
            tabControl1.Margin = new Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1140, 404);
            tabControl1.TabIndex = 14;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgvReportes);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(4, 3, 4, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4, 3, 4, 3);
            tabPage1.Size = new Size(1132, 376);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Recordatorios";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvConfiguraciones);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Margin = new Padding(4, 3, 4, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4, 3, 4, 3);
            tabPage2.Size = new Size(1132, 376);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Configuraciones";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // frmReporte
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1168, 516);
            Controls.Add(tabControl1);
            Controls.Add(btnEliminarRecordatorio);
            Controls.Add(btnEditarRecordatorio);
            Controls.Add(btnNuevoRecordatorio);
            Controls.Add(lblTitulo);
            Controls.Add(btnCargar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpFechaFin);
            Controls.Add(dtpFechaInicio);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmReporte";
            Text = "Gestión de Recordatorios";
            Load += frmReporte_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvConfiguraciones).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReportes;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio;
        private System.Windows.Forms.DateTimePicker dtpFechaFin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.DataGridView dgvConfiguraciones;
        private System.Windows.Forms.Button btnNuevoRecordatorio;
        private System.Windows.Forms.Button btnEditarRecordatorio;
        private System.Windows.Forms.Button btnEliminarRecordatorio;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
    }
}