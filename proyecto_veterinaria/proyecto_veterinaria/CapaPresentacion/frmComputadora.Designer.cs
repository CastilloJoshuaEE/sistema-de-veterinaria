using System.IO;
using System.Drawing;

namespace proyecto_veterinaria.CapaPresentacion
{
    partial class frmComputadora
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
            btnAppIcon = new PictureBox();
            lblNombreAppVeterinaria = new Label();
            btnApagarComputadora = new Button();
            ((System.ComponentModel.ISupportInitialize)btnAppIcon).BeginInit();
            SuspendLayout();
            // 
            // btnAppIcon
            // 
            btnAppIcon.Cursor = Cursors.Hand;
            btnAppIcon.ErrorImage = null;
            btnAppIcon.Image = Properties.Resources.app_icon;
            btnAppIcon.Location = new Point(279, 224);
            btnAppIcon.Name = "btnAppIcon";
            btnAppIcon.Size = new Size(81, 78);
            btnAppIcon.SizeMode = PictureBoxSizeMode.Zoom;
            btnAppIcon.TabIndex = 3;
            btnAppIcon.TabStop = false;
            btnAppIcon.Click += btnAppIcon_Click;
            // 
            // lblNombreAppVeterinaria
            // 
            lblNombreAppVeterinaria.AutoSize = true;
            lblNombreAppVeterinaria.Location = new Point(268, 314);
            lblNombreAppVeterinaria.Name = "lblNombreAppVeterinaria";
            lblNombreAppVeterinaria.Size = new Size(119, 15);
            lblNombreAppVeterinaria.TabIndex = 4;
            lblNombreAppVeterinaria.Text = "App Vida Animal S.A.";
            // 
            // btnApagarComputadora
            // 
            btnApagarComputadora.Location = new Point(21, 796);
            btnApagarComputadora.Name = "btnApagarComputadora";
            btnApagarComputadora.Size = new Size(209, 37);
            btnApagarComputadora.TabIndex = 5;
            btnApagarComputadora.Text = "Apagar computadora";
            btnApagarComputadora.UseVisualStyleBackColor = true;
            btnApagarComputadora.Click += btnApagarComputadora_Click;
            // 
            // frmComputadora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            BackgroundImage = Properties.Resources.computadora;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1580, 845);
            Controls.Add(btnApagarComputadora);
            Controls.Add(lblNombreAppVeterinaria);
            Controls.Add(btnAppIcon);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmComputadora";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Computadora de Juan";
            Load += frmComputadora_Load;
            ((System.ComponentModel.ISupportInitialize)btnAppIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox btnAppIcon;
        private Label lblNombreAppVeterinaria;
        private Button btnApagarComputadora;
    }
}