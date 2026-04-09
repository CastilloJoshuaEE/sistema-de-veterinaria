namespace CapaPresentacion
{
    partial class FrmSistema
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
            menuStrip = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            hOMEToolStripMenuItem = new ToolStripMenuItem();
            cERRARSESIONToolStripMenuItem = new ToolStripMenuItem();
            rEGISTRARSEToolStripMenuItem1 = new ToolStripMenuItem();
            moduloToolStripMenuItem = new ToolStripMenuItem();
            mASCOTASToolStripMenuItem = new ToolStripMenuItem();
            cITASToolStripMenuItem = new ToolStripMenuItem();
            sERVICIOSToolStripMenuItem = new ToolStripMenuItem();
            atencionMédicaToolStripMenuItem = new ToolStripMenuItem();
            historialMédicoToolStripMenuItem = new ToolStripMenuItem();
            aTENCIONMEDICAToolStripMenuItem = new ToolStripMenuItem();
            personasToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem1 = new ToolStripMenuItem();
            mascotasToolStripMenuItem1 = new ToolStripMenuItem();
            veterinariosToolStripMenuItem1 = new ToolStripMenuItem();
            pagosToolStripMenuItem = new ToolStripMenuItem();
            facturasToolStripMenuItem1 = new ToolStripMenuItem();
            opcionesToolStripMenuItem = new ToolStripMenuItem();
            mODOCLAROToolStripMenuItem1 = new ToolStripMenuItem();
            mODOOSCUROToolStripMenuItem1 = new ToolStripMenuItem();
            reportesToolStripMenuItem = new ToolStripMenuItem();
            reporteToolStripMenuItem = new ToolStripMenuItem();
            panelControles = new Panel();
            panelButtons = new Panel();
            btnFacturas = new Button();
            btnCitas = new Button();
            btnMascotas = new Button();
            btnClientes = new Button();
            panelSearch = new Panel();
            btnBuscar = new Button();
            searchBox = new TextBox();
            panelLogo = new Panel();
            pictureBoxLogo = new PictureBox();
            lblTitulo = new Label();
            panelMDIContainer = new Panel();
            menuStrip.SuspendLayout();
            panelControles.SuspendLayout();
            panelButtons.SuspendLayout();
            panelSearch.SuspendLayout();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, moduloToolStripMenuItem, personasToolStripMenuItem, pagosToolStripMenuItem, opcionesToolStripMenuItem, reportesToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(7, 2, 0, 2);
            menuStrip.Size = new Size(1490, 24);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hOMEToolStripMenuItem, cERRARSESIONToolStripMenuItem, rEGISTRARSEToolStripMenuItem1 });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(60, 20);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // hOMEToolStripMenuItem
            // 
            hOMEToolStripMenuItem.Name = "hOMEToolStripMenuItem";
            hOMEToolStripMenuItem.Size = new Size(256, 22);
            hOMEToolStripMenuItem.Text = "HOME";
            hOMEToolStripMenuItem.Click += hOMEToolStripMenuItem_Click;
            // 
            // cERRARSESIONToolStripMenuItem
            // 
            cERRARSESIONToolStripMenuItem.Name = "cERRARSESIONToolStripMenuItem";
            cERRARSESIONToolStripMenuItem.Size = new Size(256, 22);
            cERRARSESIONToolStripMenuItem.Text = "CERRAR SESION";
            cERRARSESIONToolStripMenuItem.Click += cERRARSESIONToolStripMenuItem_Click;
            // 
            // rEGISTRARSEToolStripMenuItem1
            // 
            rEGISTRARSEToolStripMenuItem1.Name = "rEGISTRARSEToolStripMenuItem1";
            rEGISTRARSEToolStripMenuItem1.Size = new Size(256, 22);
            rEGISTRARSEToolStripMenuItem1.Text = "REGISTRAR USUARIO DEL SISTEMA";
            rEGISTRARSEToolStripMenuItem1.Click += rEGISTRARSEToolStripMenuItem1_Click;
            // 
            // moduloToolStripMenuItem
            // 
            moduloToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mASCOTASToolStripMenuItem, cITASToolStripMenuItem, sERVICIOSToolStripMenuItem, historialMédicoToolStripMenuItem, aTENCIONMEDICAToolStripMenuItem });
            moduloToolStripMenuItem.Name = "moduloToolStripMenuItem";
            moduloToolStripMenuItem.Size = new Size(69, 20);
            moduloToolStripMenuItem.Text = "Mascotas";
            moduloToolStripMenuItem.Click += moduloToolStripMenuItem_Click;
            // 
            // mASCOTASToolStripMenuItem
            // 
            mASCOTASToolStripMenuItem.Name = "mASCOTASToolStripMenuItem";
            mASCOTASToolStripMenuItem.Size = new Size(178, 22);
            mASCOTASToolStripMenuItem.Text = "MASCOTAS";
            mASCOTASToolStripMenuItem.Click += mASCOTASToolStripMenuItem_Click;
            // 
            // cITASToolStripMenuItem
            // 
            cITASToolStripMenuItem.Name = "cITASToolStripMenuItem";
            cITASToolStripMenuItem.Size = new Size(178, 22);
            cITASToolStripMenuItem.Text = "CITAS";
            cITASToolStripMenuItem.Click += cITASToolStripMenuItem_Click;
            // 
            // sERVICIOSToolStripMenuItem
            // 
            sERVICIOSToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { atencionMédicaToolStripMenuItem });
            sERVICIOSToolStripMenuItem.Name = "sERVICIOSToolStripMenuItem";
            sERVICIOSToolStripMenuItem.Size = new Size(178, 22);
            sERVICIOSToolStripMenuItem.Text = "SERVICIOS";
            sERVICIOSToolStripMenuItem.Click += sERVICIOSToolStripMenuItem_Click;
            // 
            // atencionMédicaToolStripMenuItem
            // 
            atencionMédicaToolStripMenuItem.Name = "atencionMédicaToolStripMenuItem";
            atencionMédicaToolStripMenuItem.Size = new Size(164, 22);
            atencionMédicaToolStripMenuItem.Text = "Atencion médica";
            atencionMédicaToolStripMenuItem.Click += atencionMédicaToolStripMenuItem_Click;
            // 
            // historialMédicoToolStripMenuItem
            // 
            historialMédicoToolStripMenuItem.Name = "historialMédicoToolStripMenuItem";
            historialMédicoToolStripMenuItem.Size = new Size(178, 22);
            historialMédicoToolStripMenuItem.Text = "Historial Médico";
            historialMédicoToolStripMenuItem.Click += historialMédicoToolStripMenuItem_Click;
            // 
            // aTENCIONMEDICAToolStripMenuItem
            // 
            aTENCIONMEDICAToolStripMenuItem.Name = "aTENCIONMEDICAToolStripMenuItem";
            aTENCIONMEDICAToolStripMenuItem.Size = new Size(178, 22);
            aTENCIONMEDICAToolStripMenuItem.Text = "ATENCION MEDICA";
            aTENCIONMEDICAToolStripMenuItem.Click += aTENCIONMEDICAToolStripMenuItem_Click;
            // 
            // personasToolStripMenuItem
            // 
            personasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { clientesToolStripMenuItem1, veterinariosToolStripMenuItem1 });
            personasToolStripMenuItem.Name = "personasToolStripMenuItem";
            personasToolStripMenuItem.Size = new Size(66, 20);
            personasToolStripMenuItem.Text = "Personas";
            // 
            // clientesToolStripMenuItem1
            // 
            clientesToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { mascotasToolStripMenuItem1 });
            clientesToolStripMenuItem1.Name = "clientesToolStripMenuItem1";
            clientesToolStripMenuItem1.Size = new Size(135, 22);
            clientesToolStripMenuItem1.Text = "Clientes";
            clientesToolStripMenuItem1.Click += clientesToolStripMenuItem1_Click;
            // 
            // mascotasToolStripMenuItem1
            // 
            mascotasToolStripMenuItem1.Name = "mascotasToolStripMenuItem1";
            mascotasToolStripMenuItem1.Size = new Size(124, 22);
            mascotasToolStripMenuItem1.Text = "Mascotas";
            mascotasToolStripMenuItem1.Click += mascotasToolStripMenuItem1_Click;
            // 
            // veterinariosToolStripMenuItem1
            // 
            veterinariosToolStripMenuItem1.Name = "veterinariosToolStripMenuItem1";
            veterinariosToolStripMenuItem1.Size = new Size(135, 22);
            veterinariosToolStripMenuItem1.Text = "Veterinarios";
            veterinariosToolStripMenuItem1.Click += veterinariosToolStripMenuItem1_Click;
            // 
            // pagosToolStripMenuItem
            // 
            pagosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { facturasToolStripMenuItem1 });
            pagosToolStripMenuItem.Name = "pagosToolStripMenuItem";
            pagosToolStripMenuItem.Size = new Size(81, 20);
            pagosToolStripMenuItem.Text = "Facturación";
            // 
            // facturasToolStripMenuItem1
            // 
            facturasToolStripMenuItem1.Name = "facturasToolStripMenuItem1";
            facturasToolStripMenuItem1.Size = new Size(118, 22);
            facturasToolStripMenuItem1.Text = "Facturas";
            facturasToolStripMenuItem1.Click += facturasToolStripMenuItem1_Click;
            // 
            // opcionesToolStripMenuItem
            // 
            opcionesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mODOCLAROToolStripMenuItem1, mODOOSCUROToolStripMenuItem1 });
            opcionesToolStripMenuItem.Name = "opcionesToolStripMenuItem";
            opcionesToolStripMenuItem.Size = new Size(69, 20);
            opcionesToolStripMenuItem.Text = "Opciones";
            // 
            // mODOCLAROToolStripMenuItem1
            // 
            mODOCLAROToolStripMenuItem1.Name = "mODOCLAROToolStripMenuItem1";
            mODOCLAROToolStripMenuItem1.Size = new Size(161, 22);
            mODOCLAROToolStripMenuItem1.Text = "MODO CLARO";
            mODOCLAROToolStripMenuItem1.Click += mODOCLAROToolStripMenuItem1_Click;
            // 
            // mODOOSCUROToolStripMenuItem1
            // 
            mODOOSCUROToolStripMenuItem1.Name = "mODOOSCUROToolStripMenuItem1";
            mODOOSCUROToolStripMenuItem1.Size = new Size(161, 22);
            mODOOSCUROToolStripMenuItem1.Text = "MODO OSCURO";
            mODOOSCUROToolStripMenuItem1.Click += mODOOSCUROToolStripMenuItem1_Click;
            // 
            // reportesToolStripMenuItem
            // 
            reportesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { reporteToolStripMenuItem });
            reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            reportesToolStripMenuItem.Size = new Size(65, 20);
            reportesToolStripMenuItem.Text = "Reportes";
            // 
            // reporteToolStripMenuItem
            // 
            reporteToolStripMenuItem.Name = "reporteToolStripMenuItem";
            reporteToolStripMenuItem.Size = new Size(115, 22);
            reporteToolStripMenuItem.Text = "Reporte";
            reporteToolStripMenuItem.Click += reporteToolStripMenuItem_Click;
            // 
            // panelControles
            // 
            panelControles.Controls.Add(panelButtons);
            panelControles.Controls.Add(panelSearch);
            panelControles.Controls.Add(panelLogo);
            panelControles.Controls.Add(lblTitulo);
            panelControles.Dock = DockStyle.Top;
            panelControles.Location = new Point(0, 24);
            panelControles.Name = "panelControles";
            panelControles.Size = new Size(1490, 550);
            panelControles.TabIndex = 1;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnFacturas);
            panelButtons.Controls.Add(btnCitas);
            panelButtons.Controls.Add(btnMascotas);
            panelButtons.Controls.Add(btnClientes);
            panelButtons.Location = new Point(350, 138);
            panelButtons.Margin = new Padding(4, 3, 4, 3);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(467, 288);
            panelButtons.TabIndex = 4;
            // 
            // btnFacturas
            // 
            btnFacturas.Location = new Point(233, 144);
            btnFacturas.Margin = new Padding(4, 3, 4, 3);
            btnFacturas.Name = "btnFacturas";
            btnFacturas.Size = new Size(210, 115);
            btnFacturas.TabIndex = 3;
            btnFacturas.Text = "Facturas";
            btnFacturas.UseVisualStyleBackColor = true;
            btnFacturas.Click += btnFacturas_Click;
            // 
            // btnCitas
            // 
            btnCitas.Location = new Point(23, 144);
            btnCitas.Margin = new Padding(4, 3, 4, 3);
            btnCitas.Name = "btnCitas";
            btnCitas.Size = new Size(210, 115);
            btnCitas.TabIndex = 2;
            btnCitas.Text = "Citas";
            btnCitas.UseVisualStyleBackColor = true;
            btnCitas.Click += btnCitas_Click;
            // 
            // btnMascotas
            // 
            btnMascotas.Location = new Point(233, 23);
            btnMascotas.Margin = new Padding(4, 3, 4, 3);
            btnMascotas.Name = "btnMascotas";
            btnMascotas.Size = new Size(210, 115);
            btnMascotas.TabIndex = 1;
            btnMascotas.Text = "Mascotas";
            btnMascotas.UseVisualStyleBackColor = true;
            btnMascotas.Click += btnMascotas_Click;
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(23, 23);
            btnClientes.Margin = new Padding(4, 3, 4, 3);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(210, 115);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // panelSearch
            // 
            panelSearch.Controls.Add(btnBuscar);
            panelSearch.Controls.Add(searchBox);
            panelSearch.Location = new Point(350, 462);
            panelSearch.Margin = new Padding(4, 3, 4, 3);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(467, 58);
            panelSearch.TabIndex = 3;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(350, 12);
            btnBuscar.Margin = new Padding(4, 3, 4, 3);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(93, 35);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // searchBox
            // 
            searchBox.Location = new Point(23, 17);
            searchBox.Margin = new Padding(4, 3, 4, 3);
            searchBox.Name = "searchBox";
            searchBox.Size = new Size(314, 23);
            searchBox.TabIndex = 0;
            // 
            // panelLogo
            // 
            panelLogo.Controls.Add(pictureBoxLogo);
            panelLogo.Location = new Point(350, 58);
            panelLogo.Margin = new Padding(4, 3, 4, 3);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(467, 58);
            panelLogo.TabIndex = 2;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Dock = DockStyle.Fill;
            pictureBoxLogo.Location = new Point(0, 0);
            pictureBoxLogo.Margin = new Padding(4, 3, 4, 3);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(467, 58);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 0;
            pictureBoxLogo.TabStop = false;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitulo.Location = new Point(408, 12);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(375, 29);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Sistema de Gestión Veterinaria";
            // 
            // panelMDIContainer
            // 
            panelMDIContainer.Dock = DockStyle.Fill;
            panelMDIContainer.Location = new Point(0, 24);
            panelMDIContainer.Name = "panelMDIContainer";
            panelMDIContainer.Size = new Size(1148, 73);
            panelMDIContainer.TabIndex = 2;
            panelMDIContainer.Visible = false;
            // 
            // FrmSistema
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1490, 745);
            Controls.Add(panelControles);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmSistema";
            Text = "Sistema de Gestión Veterinaria";
            Load += FrmSistema_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            panelControles.ResumeLayout(false);
            panelControles.PerformLayout();
            panelButtons.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem archivoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hOMEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cERRARSESIONToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem moduloToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mASCOTASToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cITASToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem opcionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mODOCLAROToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem mODOOSCUROToolStripMenuItem1;
        private System.Windows.Forms.Panel panelControles;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnFacturas;
        private System.Windows.Forms.Button btnCitas;
        private System.Windows.Forms.Button btnMascotas;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelMDIContainer;
        private ToolStripMenuItem sERVICIOSToolStripMenuItem;
        private ToolStripMenuItem personasToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem1;
        private ToolStripMenuItem veterinariosToolStripMenuItem1;
        private ToolStripMenuItem rEGISTRARSEToolStripMenuItem1;
        private ToolStripMenuItem pagosToolStripMenuItem;
        private ToolStripMenuItem facturasToolStripMenuItem1;
        private ToolStripMenuItem mascotasToolStripMenuItem1;
        private ToolStripMenuItem historialMédicoToolStripMenuItem;
        private ToolStripMenuItem atencionMédicaToolStripMenuItem;
        private ToolStripMenuItem reportesToolStripMenuItem;
        private ToolStripMenuItem reporteToolStripMenuItem;
        private ToolStripMenuItem aTENCIONMEDICAToolStripMenuItem;
    }
}