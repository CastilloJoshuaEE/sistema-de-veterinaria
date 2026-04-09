using CapaNegocio;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace CapaPresentacion
{ 
    partial class frmNotificacion
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Label lblDetalles;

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
            lblMensaje = new Label();
            btnAceptar = new Button();
            lblDetalles = new Label();
            SuspendLayout();
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblMensaje.Location = new Point(20, 20);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(560, 120);
            lblMensaje.TabIndex = 2;
            lblMensaje.Text = "...";
            // 
            // btnAceptar
            // 
            btnAceptar.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnAceptar.Location = new Point(20, 143);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(249, 36);
            btnAceptar.TabIndex = 1;
            btnAceptar.Text = "Ok, no notificar más";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // lblDetalles
            // 
            lblDetalles.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblDetalles.Location = new Point(20, 150);
            lblDetalles.Name = "lblDetalles";
            lblDetalles.Size = new Size(560, 120);
            lblDetalles.TabIndex = 3;
            lblDetalles.Text = "...";
            // 
            // frmNotificacion
            // 
            AcceptButton = btnAceptar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 350);
            Controls.Add(btnAceptar);
            Controls.Add(lblDetalles);
            Controls.Add(lblMensaje);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmNotificacion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Notificación";
            ResumeLayout(false);
        }
    }
}