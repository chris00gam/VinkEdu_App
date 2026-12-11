namespace VinkEdu_App.Presentacion
{
    partial class FrmMenu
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
            menuStrip1 = new MenuStrip();
            mnuPersonas = new ToolStripMenuItem();
            mnuTutores = new ToolStripMenuItem();
            mnuInscripciones = new ToolStripMenuItem();
            mnuHoras = new ToolStripMenuItem();
            mnuReportes = new ToolStripMenuItem();
            mnuCuenta = new ToolStripMenuItem();
            mnuCambiarClave = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblUsuario = new ToolStripStatusLabel();
            lblFecha = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuPersonas, mnuTutores, mnuInscripciones, mnuHoras, mnuReportes, mnuCuenta });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            // mnuPersonas
            mnuPersonas.Name = "mnuPersonas";
            mnuPersonas.Size = new Size(67, 20);
            mnuPersonas.Text = "Personas";
            mnuPersonas.Click += mnuPersonas_Click;

            // mnuTutores
            mnuTutores.Name = "mnuTutores";
            mnuTutores.Size = new Size(58, 20);
            mnuTutores.Text = "Tutores";
            mnuTutores.Click += mnuTutores_Click;

            // mnuInscripciones
            mnuInscripciones.Name = "mnuInscripciones";
            mnuInscripciones.Size = new Size(89, 20);
            mnuInscripciones.Text = "Inscripciones";
            mnuInscripciones.Click += mnuInscripciones_Click;

            // mnuHoras
            mnuHoras.Name = "mnuHoras";
            mnuHoras.Size = new Size(110, 20);
            mnuHoras.Text = "Registro de horas";
            mnuHoras.Click += mnuHoras_Click;

            // mnuReportes
            mnuReportes.Name = "mnuReportes";
            mnuReportes.Size = new Size(66, 20);
            mnuReportes.Text = "Reportes";
            mnuReportes.Click += mnuReportes_Click;

            // mnuCuenta
            mnuCuenta.DropDownItems.AddRange(new ToolStripItem[] { mnuCambiarClave, mnuSalir });
            mnuCuenta.Name = "mnuCuenta";
            mnuCuenta.Size = new Size(57, 20);
            mnuCuenta.Text = "Cuenta";

            // mnuCambiarClave
            mnuCambiarClave.Name = "mnuCambiarClave";
            mnuCambiarClave.Size = new Size(180, 22);
            mnuCambiarClave.Text = "Cambiar contraseña";
            mnuCambiarClave.Click += mnuCambiarClave_Click;

            // mnuSalir
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(180, 22);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += mnuSalir_Click;

            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblUsuario, lblFecha });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";

            // lblUsuario
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(47, 17);
            lblUsuario.Text = "Usuario:";

            // lblFecha
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 17);
            lblFecha.Text = "Fecha:";

            // FrmMenu
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VinkEdu - Menú Principal";
            FormClosed += FrmMenu_FormClosed;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuPersonas;
        private ToolStripMenuItem mnuTutores;
        private ToolStripMenuItem mnuInscripciones;
        private ToolStripMenuItem mnuHoras;
        private ToolStripMenuItem mnuReportes;
        private ToolStripMenuItem mnuCuenta;
        private ToolStripMenuItem mnuCambiarClave;
        private ToolStripMenuItem mnuSalir;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblUsuario;
        private ToolStripStatusLabel lblFecha;
    }
}