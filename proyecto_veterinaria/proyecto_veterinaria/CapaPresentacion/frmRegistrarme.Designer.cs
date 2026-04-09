namespace CapaPresentacion
{
    partial class frmRegistrarme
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistrarme));
            panelHeader = new Panel();
            btnCerrar = new Button();
            lblTitulo = new Label();
            panelContenido = new Panel();
            txtConfirmarPass = new TextBox();
            lblConfirmarPass = new Label();
            txtCorreo = new TextBox();
            lblCorreo = new Label();
            txtPass = new TextBox();
            lblPass = new Label();
            txtUser = new TextBox();
            lblUser = new Label();
            btnRegistrar = new Button();
            cerrar = new Button();
            panelHeader.SuspendLayout();
            panelContenido.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(0, 122, 204);
            panelHeader.Controls.Add(cerrar);
            panelHeader.Controls.Add(btnCerrar);
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(350, 54);
            panelHeader.TabIndex = 0;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Location = new Point(273, 12);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(65, 30);
            btnCerrar.TabIndex = 1;
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(10, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(159, 21);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registro de Usuario";
            // 
            // panelContenido
            // 
            panelContenido.Controls.Add(txtConfirmarPass);
            panelContenido.Controls.Add(lblConfirmarPass);
            panelContenido.Controls.Add(txtCorreo);
            panelContenido.Controls.Add(lblCorreo);
            panelContenido.Controls.Add(txtPass);
            panelContenido.Controls.Add(lblPass);
            panelContenido.Controls.Add(txtUser);
            panelContenido.Controls.Add(lblUser);
            panelContenido.Controls.Add(btnRegistrar);
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(0, 54);
            panelContenido.Name = "panelContenido";
            panelContenido.Padding = new Padding(20);
            panelContenido.Size = new Size(350, 284);
            panelContenido.TabIndex = 1;
            // 
            // txtConfirmarPass
            // 
            txtConfirmarPass.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtConfirmarPass.Location = new Point(20, 180);
            txtConfirmarPass.Name = "txtConfirmarPass";
            txtConfirmarPass.PasswordChar = '*';
            txtConfirmarPass.Size = new Size(300, 25);
            txtConfirmarPass.TabIndex = 3;
            // 
            // lblConfirmarPass
            // 
            lblConfirmarPass.AutoSize = true;
            lblConfirmarPass.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblConfirmarPass.Location = new Point(20, 160);
            lblConfirmarPass.Name = "lblConfirmarPass";
            lblConfirmarPass.Size = new Size(141, 19);
            lblConfirmarPass.TabIndex = 7;
            lblConfirmarPass.Text = "Confirmar contraseña";
            // 
            // txtCorreo
            // 
            txtCorreo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtCorreo.Location = new Point(20, 82);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(300, 25);
            txtCorreo.TabIndex = 2;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblCorreo.Location = new Point(20, 51);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(121, 19);
            lblCorreo.TabIndex = 5;
            lblCorreo.Text = "Correo electrónico";
            // 
            // txtPass
            // 
            txtPass.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtPass.Location = new Point(20, 132);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(300, 25);
            txtPass.TabIndex = 1;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblPass.Location = new Point(23, 110);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(79, 19);
            lblPass.TabIndex = 3;
            lblPass.Text = "Contraseña";
            // 
            // txtUser
            // 
            txtUser.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtUser.Location = new Point(20, 23);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(300, 25);
            txtUser.TabIndex = 0;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblUser.Location = new Point(20, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(127, 19);
            lblUser.TabIndex = 1;
            lblUser.Text = "Nombre de usuario";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(0, 122, 204);
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(20, 220);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(300, 30);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrarse";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // cerrar
            // 
            cerrar.FlatAppearance.BorderSize = 0;
            cerrar.FlatStyle = FlatStyle.Flat;
            cerrar.Image = (Image)resources.GetObject("cerrar.Image");
            cerrar.Location = new Point(286, 14);
            cerrar.Name = "cerrar";
            cerrar.Size = new Size(34, 26);
            cerrar.TabIndex = 5;
            cerrar.UseVisualStyleBackColor = true;
            // 
            // frmRegistrarme
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(350, 338);
            Controls.Add(panelContenido);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmRegistrarme";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de Usuario";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelContenido.ResumeLayout(false);
            panelContenido.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelHeader;
        private Button btnCerrar;
        private Label lblTitulo;
        private Panel panelContenido;
        private TextBox txtConfirmarPass;
        private Label lblConfirmarPass;
        private TextBox txtCorreo;
        private Label lblCorreo;
        private TextBox txtPass;
        private Label lblPass;
        private TextBox txtUser;
        private Label lblUser;
        private Button btnRegistrar;
        private Button cerrar;
    }
}