namespace CapaPresentacion
{
    partial class frmCalendarioCitasMedicas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (recordatorioTimer != null)
                {
                    recordatorioTimer.Dispose();
                    recordatorioTimer = null;
                }

                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            monthCalendar1 = new MonthCalendar();
            dataGridViewCitas = new DataGridView();
            btnHoy = new Button();
            btnAnterior = new Button();
            btnSiguiente = new Button();
            panel1 = new Panel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCitas).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // monthCalendar1
            // 
            monthCalendar1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            monthCalendar1.Location = new Point(358, 59);
            monthCalendar1.Margin = new Padding(10);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 0;
            monthCalendar1.DateChanged += monthCalendar1_DateChanged;
            monthCalendar1.DateSelected += monthCalendar1_DateSelected;
            // 
            // dataGridViewCitas
            // 
            dataGridViewCitas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCitas.Location = new Point(16, 282);
            dataGridViewCitas.Margin = new Padding(4, 3, 4, 3);
            dataGridViewCitas.Name = "dataGridViewCitas";
            dataGridViewCitas.Size = new Size(891, 264);
            dataGridViewCitas.TabIndex = 1;
            dataGridViewCitas.CellClick += dataGridViewCitas_CellClick;
            // 
            // btnHoy
            // 
            btnHoy.Location = new Point(405, 234);
            btnHoy.Margin = new Padding(4, 3, 4, 3);
            btnHoy.Name = "btnHoy";
            btnHoy.Size = new Size(88, 27);
            btnHoy.TabIndex = 2;
            btnHoy.Text = "Hoy";
            btnHoy.UseVisualStyleBackColor = true;
            btnHoy.Click += btnHoy_Click;
            // 
            // btnAnterior
            // 
            btnAnterior.Location = new Point(311, 234);
            btnAnterior.Margin = new Padding(4, 3, 4, 3);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(88, 27);
            btnAnterior.TabIndex = 3;
            btnAnterior.Text = "< Mes";
            btnAnterior.UseVisualStyleBackColor = true;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // btnSiguiente
            // 
            btnSiguiente.Location = new Point(500, 234);
            btnSiguiente.Margin = new Padding(4, 3, 4, 3);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(88, 27);
            btnSiguiente.TabIndex = 4;
            btnSiguiente.Text = "Mes >";
            btnSiguiente.UseVisualStyleBackColor = true;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(933, 46);
            panel1.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(16, 12);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(166, 20);
            label1.TabIndex = 0;
            label1.Text = "Calendario de Citas";
            // 
            // frmCalendarioCitasMedicas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 623);
            Controls.Add(panel1);
            Controls.Add(btnSiguiente);
            Controls.Add(btnAnterior);
            Controls.Add(btnHoy);
            Controls.Add(dataGridViewCitas);
            Controls.Add(monthCalendar1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmCalendarioCitasMedicas";
            Text = "Calendario de Citas Médicas";
            FormClosing += frmCalendarioCitasMedicas_FormClosing;
            Load += frmCalendarioCitasMedicas_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewCitas).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.DataGridView dataGridViewCitas;
        private System.Windows.Forms.Button btnHoy;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnSiguiente;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
    }
}