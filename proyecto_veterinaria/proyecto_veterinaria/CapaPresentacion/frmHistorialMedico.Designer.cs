namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmHistorialMedico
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
            panel1 = new Panel();
            label1 = new Label();
            btnActualizarFicha = new Button();
            btnBuscarMascota = new Button();
            groupBox1 = new GroupBox();
            lblFotoMascota = new Label();
            picFotoMascota = new PictureBox();
            lblFechaNacimiento = new Label();
            label7 = new Label();
            lblSexo = new Label();
            lblRaza = new Label();
            label3 = new Label();
            lblEspecie = new Label();
            label4 = new Label();
            lblNombreMascota = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            lblTelefonoCliente = new Label();
            lblCedulaCliente = new Label();
            label8 = new Label();
            lblNombreCliente = new Label();
            label6 = new Label();
            tabControl1 = new TabControl();
            tabPage3 = new TabPage();
            dgvVacunas = new DataGridView();
            lblTotalVacunas = new Label();
            tabPage1 = new TabPage();
            dgvHistorial = new DataGridView();
            lblTotalRegistros = new Label();
            tabPage2 = new TabPage();
            dgvFichaMedica = new DataGridView();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFotoMascota).BeginInit();
            groupBox2.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVacunas).BeginInit();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFichaMedica).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 122, 204);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1167, 58);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(14, 14);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(280, 24);
            label1.TabIndex = 0;
            label1.Text = "Historial médico por mascota";
            // 
            // btnActualizarFicha
            // 
            btnActualizarFicha.Location = new Point(164, 118);
            btnActualizarFicha.Margin = new Padding(4, 3, 4, 3);
            btnActualizarFicha.Name = "btnActualizarFicha";
            btnActualizarFicha.Size = new Size(117, 35);
            btnActualizarFicha.TabIndex = 1;
            btnActualizarFicha.Text = "Actualizar Ficha";
            btnActualizarFicha.UseVisualStyleBackColor = true;
            // 
            // btnBuscarMascota
            // 
            btnBuscarMascota.Location = new Point(26, 118);
            btnBuscarMascota.Margin = new Padding(4, 3, 4, 3);
            btnBuscarMascota.Name = "btnBuscarMascota";
            btnBuscarMascota.Size = new Size(117, 35);
            btnBuscarMascota.TabIndex = 0;
            btnBuscarMascota.Text = "Buscar Mascota";
            btnBuscarMascota.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblFotoMascota);
            groupBox1.Controls.Add(picFotoMascota);
            groupBox1.Controls.Add(lblFechaNacimiento);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(lblSexo);
            groupBox1.Controls.Add(lblRaza);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(lblEspecie);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(lblNombreMascota);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 69);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(560, 173);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos de la Mascota";
            // 
            // lblFotoMascota
            // 
            lblFotoMascota.AutoSize = true;
            lblFotoMascota.Location = new Point(368, 20);
            lblFotoMascota.Name = "lblFotoMascota";
            lblFotoMascota.Size = new Size(34, 15);
            lblFotoMascota.TabIndex = 10;
            lblFotoMascota.Text = "Foto:";
            // 
            // picFotoMascota
            // 
            picFotoMascota.BorderStyle = BorderStyle.FixedSingle;
            picFotoMascota.Location = new Point(356, 40);
            picFotoMascota.Name = "picFotoMascota";
            picFotoMascota.Size = new Size(124, 113);
            picFotoMascota.SizeMode = PictureBoxSizeMode.Zoom;
            picFotoMascota.TabIndex = 0;
            picFotoMascota.TabStop = false;
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(140, 138);
            lblFechaNacimiento.Margin = new Padding(4, 0, 4, 0);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(0, 15);
            lblFechaNacimiento.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 138);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(106, 15);
            label7.TabIndex = 8;
            label7.Text = "Fecha Nacimiento:";
            // 
            // lblSexo
            // 
            lblSexo.AutoSize = true;
            lblSexo.Location = new Point(140, 104);
            lblSexo.Margin = new Padding(4, 0, 4, 0);
            lblSexo.Name = "lblSexo";
            lblSexo.Size = new Size(0, 15);
            lblSexo.TabIndex = 7;
            // 
            // lblRaza
            // 
            lblRaza.AutoSize = true;
            lblRaza.Location = new Point(140, 69);
            lblRaza.Margin = new Padding(4, 0, 4, 0);
            lblRaza.Name = "lblRaza";
            lblRaza.Size = new Size(0, 15);
            lblRaza.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 103);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 4;
            label3.Text = "Sexo:";
            // 
            // lblEspecie
            // 
            lblEspecie.AutoSize = true;
            lblEspecie.Location = new Point(140, 35);
            lblEspecie.Margin = new Padding(4, 0, 4, 0);
            lblEspecie.Name = "lblEspecie";
            lblEspecie.Size = new Size(0, 15);
            lblEspecie.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 69);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 2;
            label4.Text = "Raza:";
            // 
            // lblNombreMascota
            // 
            lblNombreMascota.AutoSize = true;
            lblNombreMascota.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblNombreMascota.Location = new Point(140, 0);
            lblNombreMascota.Margin = new Padding(4, 0, 4, 0);
            lblNombreMascota.Name = "lblNombreMascota";
            lblNombreMascota.Size = new Size(0, 17);
            lblNombreMascota.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 34);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 0;
            label2.Text = "Especie:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblTelefonoCliente);
            groupBox2.Controls.Add(lblCedulaCliente);
            groupBox2.Controls.Add(btnActualizarFicha);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(btnBuscarMascota);
            groupBox2.Controls.Add(lblNombreCliente);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(583, 69);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(560, 173);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos del Propietario";
            // 
            // lblTelefonoCliente
            // 
            lblTelefonoCliente.AutoSize = true;
            lblTelefonoCliente.Location = new Point(140, 69);
            lblTelefonoCliente.Margin = new Padding(4, 0, 4, 0);
            lblTelefonoCliente.Name = "lblTelefonoCliente";
            lblTelefonoCliente.Size = new Size(0, 15);
            lblTelefonoCliente.TabIndex = 5;
            // 
            // lblCedulaCliente
            // 
            lblCedulaCliente.AutoSize = true;
            lblCedulaCliente.Location = new Point(140, 35);
            lblCedulaCliente.Margin = new Padding(4, 0, 4, 0);
            lblCedulaCliente.Name = "lblCedulaCliente";
            lblCedulaCliente.Size = new Size(0, 15);
            lblCedulaCliente.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(26, 69);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(55, 15);
            label8.TabIndex = 2;
            label8.Text = "Teléfono:";
            // 
            // lblNombreCliente
            // 
            lblNombreCliente.AutoSize = true;
            lblNombreCliente.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblNombreCliente.Location = new Point(140, 0);
            lblNombreCliente.Margin = new Padding(4, 0, 4, 0);
            lblNombreCliente.Name = "lblNombreCliente";
            lblNombreCliente.Size = new Size(0, 17);
            lblNombreCliente.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 34);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(44, 15);
            label6.TabIndex = 0;
            label6.Text = "Cédula";
            label6.Click += label6_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 254);
            tabControl1.Margin = new Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1132, 485);
            tabControl1.TabIndex = 4;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvVacunas);
            tabPage3.Controls.Add(lblTotalVacunas);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(1124, 457);
            tabPage3.TabIndex = 0;
            tabPage3.Text = "Vacunas";
            // 
            // dgvVacunas
            // 
            dgvVacunas.AllowUserToAddRows = false;
            dgvVacunas.AllowUserToDeleteRows = false;
            dgvVacunas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVacunas.Dock = DockStyle.Fill;
            dgvVacunas.Location = new Point(0, 0);
            dgvVacunas.Name = "dgvVacunas";
            dgvVacunas.ReadOnly = true;
            dgvVacunas.Size = new Size(1124, 434);
            dgvVacunas.TabIndex = 0;
            // 
            // lblTotalVacunas
            // 
            lblTotalVacunas.Dock = DockStyle.Bottom;
            lblTotalVacunas.Location = new Point(0, 434);
            lblTotalVacunas.Name = "lblTotalVacunas";
            lblTotalVacunas.Size = new Size(1124, 23);
            lblTotalVacunas.TabIndex = 1;
            lblTotalVacunas.Text = "Total vacunas aplicadas: 0";
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgvHistorial);
            tabPage1.Controls.Add(lblTotalRegistros);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(4, 3, 4, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4, 3, 4, 3);
            tabPage1.Size = new Size(1124, 457);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Historial Médico";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvHistorial
            // 
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AllowUserToResizeRows = false;
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.Location = new Point(7, 7);
            dgvHistorial.Margin = new Padding(4, 3, 4, 3);
            dgvHistorial.MultiSelect = false;
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.Size = new Size(1108, 404);
            dgvHistorial.TabIndex = 0;
            // 
            // lblTotalRegistros
            // 
            lblTotalRegistros.AutoSize = true;
            lblTotalRegistros.Location = new Point(7, 421);
            lblTotalRegistros.Margin = new Padding(4, 0, 4, 0);
            lblTotalRegistros.Name = "lblTotalRegistros";
            lblTotalRegistros.Size = new Size(92, 15);
            lblTotalRegistros.TabIndex = 1;
            lblTotalRegistros.Text = "Total registros: 0";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvFichaMedica);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Margin = new Padding(4, 3, 4, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4, 3, 4, 3);
            tabPage2.Size = new Size(1124, 457);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Ficha Médica";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvFichaMedica
            // 
            dgvFichaMedica.AllowUserToAddRows = false;
            dgvFichaMedica.AllowUserToDeleteRows = false;
            dgvFichaMedica.AllowUserToResizeRows = false;
            dgvFichaMedica.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFichaMedica.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFichaMedica.Location = new Point(7, 7);
            dgvFichaMedica.Margin = new Padding(4, 3, 4, 3);
            dgvFichaMedica.MultiSelect = false;
            dgvFichaMedica.Name = "dgvFichaMedica";
            dgvFichaMedica.ReadOnly = true;
            dgvFichaMedica.RowHeadersVisible = false;
            dgvFichaMedica.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFichaMedica.Size = new Size(1108, 438);
            dgvFichaMedica.TabIndex = 0;
            // 
            // frmHistorialMedico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1167, 758);
            Controls.Add(tabControl1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmHistorialMedico";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Historial Médico de Mascota";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFotoMascota).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVacunas).EndInit();
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFichaMedica).EndInit();
            ResumeLayout(false);
        }
        // Declaración de controles del formulario
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnActualizarFicha;
        private System.Windows.Forms.Button btnBuscarMascota;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblFechaNacimiento;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.Label lblRaza;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblEspecie;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblNombreMascota;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblTelefonoCliente;
        private System.Windows.Forms.Label lblCedulaCliente;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblNombreCliente;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Windows.Forms.Label lblTotalRegistros;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvFichaMedica;
        private PictureBox picFotoMascota;
        private Label lblFotoMascota;
        private TabPage tabPage3;
        private DataGridView dgvVacunas;
        private Label lblTotalVacunas;
    }
}