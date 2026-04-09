namespace CapaPresentacion
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            cerrar = new Button();
            pictureBox1 = new PictureBox();
            user = new TextBox();
            label1 = new Label();
            pass = new TextBox();
            checkBox_mostrar = new CheckBox();
            ingresar = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // cerrar
            // 
            cerrar.FlatAppearance.BorderSize = 0;
            cerrar.FlatStyle = FlatStyle.Flat;
            cerrar.Image = (Image)resources.GetObject("cerrar.Image");
            cerrar.Location = new Point(244, 12);
            cerrar.Name = "cerrar";
            cerrar.Size = new Size(34, 26);
            cerrar.TabIndex = 4;
            cerrar.UseVisualStyleBackColor = true;
            cerrar.Click += cerrar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(62, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 124);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // user
            // 
            user.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            user.ForeColor = Color.Gray;
            user.Location = new Point(12, 151);
            user.Name = "user";
            user.Size = new Size(185, 22);
            user.TabIndex = 1;
            user.Text = "Ingrese su usuario";
            user.TextAlign = HorizontalAlignment.Center;
            user.Enter += user_Enter;
            user.Leave += user_Leave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(76, 224);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 3;
            // 
            // pass
            // 
            pass.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            pass.ForeColor = Color.Gray;
            pass.Location = new Point(7, 209);
            pass.Name = "pass";
            pass.Size = new Size(190, 22);
            pass.TabIndex = 2;
            pass.Text = "Ingrese su contraseña";
            pass.TextAlign = HorizontalAlignment.Center;
            pass.Enter += pass_Enter;
            pass.Leave += pass_Leave;
            // 
            // checkBox_mostrar
            // 
            checkBox_mostrar.AutoSize = true;
            checkBox_mostrar.Font = new Font("Yu Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            checkBox_mostrar.Location = new Point(203, 209);
            checkBox_mostrar.Name = "checkBox_mostrar";
            checkBox_mostrar.Size = new Size(75, 21);
            checkBox_mostrar.TabIndex = 3;
            checkBox_mostrar.Text = "Mostrar";
            checkBox_mostrar.UseVisualStyleBackColor = true;
            checkBox_mostrar.CheckedChanged += checkBox_mostrar_CheckedChanged;
            // 
            // ingresar
            // 
            ingresar.BackColor = Color.DeepSkyBlue;
            ingresar.FlatAppearance.BorderSize = 0;
            ingresar.FlatStyle = FlatStyle.Flat;
            ingresar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            ingresar.ForeColor = Color.White;
            ingresar.Location = new Point(12, 246);
            ingresar.Name = "ingresar";
            ingresar.Size = new Size(93, 24);
            ingresar.TabIndex = 4;
            ingresar.Text = "Ingresar";
            ingresar.UseVisualStyleBackColor = false;
            ingresar.Click += ingresar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.Blue;
            label2.Location = new Point(156, 251);
            label2.Name = "label2";
            label2.Size = new Size(64, 16);
            label2.TabIndex = 7;
            label2.Text = "Registrate";
            label2.Click += label2_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(293, 288);
            Controls.Add(cerrar);
            Controls.Add(label2);
            Controls.Add(ingresar);
            Controls.Add(checkBox_mostrar);
            Controls.Add(pass);
            Controls.Add(user);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inicio de Sesión";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button cerrar;
        private PictureBox pictureBox1;
        private TextBox user;
        private Label label1;
        private TextBox pass;
        private CheckBox checkBox_mostrar;
        private Button ingresar;
        private Label label2;
    }
}