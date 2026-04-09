namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmEditarFichaMedica
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblAlergias;
        private System.Windows.Forms.TextBox txtAlergias;
        private System.Windows.Forms.Label lblEnfermedadesCronicas;
        private System.Windows.Forms.TextBox txtEnfermedadesCronicas;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAlergias = new System.Windows.Forms.Label();
            this.txtAlergias = new System.Windows.Forms.TextBox();
            this.lblEnfermedadesCronicas = new System.Windows.Forms.Label();
            this.txtEnfermedadesCronicas = new System.Windows.Forms.TextBox();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblAlergias
            // 
            this.lblAlergias.AutoSize = true;
            this.lblAlergias.Location = new System.Drawing.Point(12, 15);
            this.lblAlergias.Name = "lblAlergias";
            this.lblAlergias.Size = new System.Drawing.Size(48, 13);
            this.lblAlergias.TabIndex = 0;
            this.lblAlergias.Text = "Alergias:";
            // 
            // txtAlergias
            // 
            this.txtAlergias.Location = new System.Drawing.Point(130, 12);
            this.txtAlergias.Multiline = true;
            this.txtAlergias.Name = "txtAlergias";
            this.txtAlergias.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAlergias.Size = new System.Drawing.Size(300, 60);
            this.txtAlergias.TabIndex = 1;
            // 
            // lblEnfermedadesCronicas
            // 
            this.lblEnfermedadesCronicas.AutoSize = true;
            this.lblEnfermedadesCronicas.Location = new System.Drawing.Point(12, 90);
            this.lblEnfermedadesCronicas.Name = "lblEnfermedadesCronicas";
            this.lblEnfermedadesCronicas.Size = new System.Drawing.Size(121, 13);
            this.lblEnfermedadesCronicas.TabIndex = 2;
            this.lblEnfermedadesCronicas.Text = "Enfermedades Crónicas:";
            // 
            // txtEnfermedadesCronicas
            // 
            this.txtEnfermedadesCronicas.Location = new System.Drawing.Point(130, 87);
            this.txtEnfermedadesCronicas.Multiline = true;
            this.txtEnfermedadesCronicas.Name = "txtEnfermedadesCronicas";
            this.txtEnfermedadesCronicas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEnfermedadesCronicas.Size = new System.Drawing.Size(300, 60);
            this.txtEnfermedadesCronicas.TabIndex = 3;
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(12, 165);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(81, 13);
            this.lblObservaciones.TabIndex = 4;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Location = new System.Drawing.Point(130, 162);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservaciones.Size = new System.Drawing.Size(300, 60);
            this.txtObservaciones.TabIndex = 5;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(130, 240);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(100, 30);
            this.btnGuardar.TabIndex = 6;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(240, 240);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 30);
            this.btnCancelar.TabIndex = 7;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // frmEditarFichaMedica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 290);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtObservaciones);
            this.Controls.Add(this.lblObservaciones);
            this.Controls.Add(this.txtEnfermedadesCronicas);
            this.Controls.Add(this.lblEnfermedadesCronicas);
            this.Controls.Add(this.txtAlergias);
            this.Controls.Add(this.lblAlergias);
            this.Name = "frmEditarFichaMedica";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Editar Ficha Médica";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
