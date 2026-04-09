namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmNuevoRecordatorio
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
            txtMensaje = new TextBox();
            label1 = new Label();
            btnAceptar = new Button();
            btnCancelar = new Button();
            label2 = new Label();
            cmbTipo = new ComboBox();
            cmbCorreoUsuario = new ComboBox();
            label3 = new Label();
            cmbCita = new ComboBox();
            label4 = new Label();
            cmbVacuna = new ComboBox();
            label5 = new Label();
            cmbAnticipacion = new ComboBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // txtMensaje
            // 
            txtMensaje.Location = new Point(14, 136);
            txtMensaje.Margin = new Padding(4, 3, 4, 3);
            txtMensaje.Multiline = true;
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(419, 115);
            txtMensaje.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 118);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 1;
            label1.Text = "Mensaje";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(252, 282);
            btnAceptar.Margin = new Padding(4, 3, 4, 3);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(88, 27);
            btnAceptar.TabIndex = 6;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(346, 282);
            btnCancelar.Margin = new Padding(4, 3, 4, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(88, 27);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 10);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(30, 15);
            label2.TabIndex = 5;
            label2.Text = "Tipo";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(14, 29);
            cmbTipo.Margin = new Padding(4, 3, 4, 3);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(140, 23);
            cmbTipo.TabIndex = 0;
            cmbTipo.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
            // 
            // cmbCorreoUsuario
            // 
            cmbCorreoUsuario.FormattingEnabled = true;
            cmbCorreoUsuario.Location = new Point(162, 29);
            cmbCorreoUsuario.Margin = new Padding(4, 3, 4, 3);
            cmbCorreoUsuario.Name = "cmbCorreoUsuario";
            cmbCorreoUsuario.Size = new Size(233, 23);
            cmbCorreoUsuario.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(159, 10);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(105, 15);
            label3.TabIndex = 7;
            label3.Text = "Correo del Usuario";
            // 
            // cmbCita
            // 
            cmbCita.Enabled = false;
            cmbCita.FormattingEnabled = true;
            cmbCita.Location = new Point(14, 75);
            cmbCita.Margin = new Padding(4, 3, 4, 3);
            cmbCita.Name = "cmbCita";
            cmbCita.Size = new Size(233, 23);
            cmbCita.TabIndex = 2;
            cmbCita.SelectedIndexChanged += cmbCita_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 57);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(28, 15);
            label4.TabIndex = 9;
            label4.Text = "Cita";
            // 
            // cmbVacuna
            // 
            cmbVacuna.Enabled = false;
            cmbVacuna.FormattingEnabled = true;
            cmbVacuna.Location = new Point(254, 75);
            cmbVacuna.Margin = new Padding(4, 3, 4, 3);
            cmbVacuna.Name = "cmbVacuna";
            cmbVacuna.Size = new Size(181, 23);
            cmbVacuna.TabIndex = 3;
            cmbVacuna.SelectedIndexChanged += cmbVacuna_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(251, 57);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 11;
            label5.Text = "Vacuna";
            // 
            // cmbAnticipacion
            // 
            cmbAnticipacion.FormattingEnabled = true;
            cmbAnticipacion.Location = new Point(14, 282);
            cmbAnticipacion.Margin = new Padding(4, 3, 4, 3);
            cmbAnticipacion.Name = "cmbAnticipacion";
            cmbAnticipacion.Size = new Size(140, 23);
            cmbAnticipacion.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 263);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(74, 15);
            label6.TabIndex = 13;
            label6.Text = "Anticipación";
            // 
            // frmNuevoRecordatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 322);
            Controls.Add(cmbAnticipacion);
            Controls.Add(label6);
            Controls.Add(cmbVacuna);
            Controls.Add(label5);
            Controls.Add(cmbCita);
            Controls.Add(label4);
            Controls.Add(cmbCorreoUsuario);
            Controls.Add(label3);
            Controls.Add(cmbTipo);
            Controls.Add(label2);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(label1);
            Controls.Add(txtMensaje);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmNuevoRecordatorio";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nuevo Recordatorio";
            Load += frmNuevoRecordatorio_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMensaje;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.ComboBox cmbCorreoUsuario;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbCita;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbVacuna;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbAnticipacion;
        private System.Windows.Forms.Label label6;
    }
}