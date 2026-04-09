namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmBuscarInstrumento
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
            dgvInstrumentos = new DataGridView();
            btnCancelar = new Button();
            btnSeleccionar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvInstrumentos).BeginInit();
            SuspendLayout();
            // 
            // dgvInstrumentos
            // 
            dgvInstrumentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInstrumentos.Location = new Point(12, 12);
            dgvInstrumentos.Name = "dgvInstrumentos";
            dgvInstrumentos.RowTemplate.Height = 25;
            dgvInstrumentos.Size = new Size(363, 150);
            dgvInstrumentos.TabIndex = 0;
            dgvInstrumentos.CellClick += dgvInstrumentos_CellClick;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(50, 168);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.Location = new Point(217, 168);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(75, 23);
            btnSeleccionar.TabIndex = 2;
            btnSeleccionar.Text = "Seleccionar";
            btnSeleccionar.UseVisualStyleBackColor = true;
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // frmBuscarInstrumento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(412, 221);
            Controls.Add(btnSeleccionar);
            Controls.Add(btnCancelar);
            Controls.Add(dgvInstrumentos);
            Name = "frmBuscarInstrumento";
            Text = "Buscar instrumento médico";
            Load += frmBuscarInstrumento_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInstrumentos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvInstrumentos;
        private Button btnCancelar;
        private Button btnSeleccionar;
    }
}