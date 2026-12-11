namespace VinkEdu_App.Presentacion
{
    partial class FrmTutores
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
            lblCi = new Label();
            txtCi = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            btnGuardar = new Button();
            dgvTutores = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTutores).BeginInit();
            SuspendLayout();

            // lblCi
            lblCi.AutoSize = true;
            lblCi.Location = new Point(25, 25);
            lblCi.Name = "lblCi";
            lblCi.Size = new Size(21, 15);
            lblCi.TabIndex = 0;
            lblCi.Text = "CI:";

            // txtCi
            txtCi.Location = new Point(25, 45);
            txtCi.Name = "txtCi";
            txtCi.Size = new Size(140, 23);
            txtCi.TabIndex = 1;

            // lblNombre
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(185, 25);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";

            // txtNombre
            txtNombre.Location = new Point(185, 45);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(210, 23);
            txtNombre.TabIndex = 3;

            // lblTelefono
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(415, 25);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(56, 15);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono:";

            // txtTelefono
            txtTelefono.Location = new Point(415, 45);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(140, 23);
            txtTelefono.TabIndex = 5;

            // btnGuardar
            btnGuardar.Location = new Point(25, 85);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 30);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar tutor";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;

            // dgvTutores
            dgvTutores.AllowUserToAddRows = false;
            dgvTutores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTutores.Location = new Point(25, 130);
            dgvTutores.Name = "dgvTutores";
            dgvTutores.ReadOnly = true;
            dgvTutores.Size = new Size(530, 220);
            dgvTutores.TabIndex = 7;

            // FrmTutores
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 375);
            Controls.Add(dgvTutores);
            Controls.Add(btnGuardar);
            Controls.Add(txtTelefono);
            Controls.Add(lblTelefono);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(txtCi);
            Controls.Add(lblCi);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmTutores";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Tutores";
            ((System.ComponentModel.ISupportInitialize)dgvTutores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCi;
        private TextBox txtCi;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Button btnGuardar;
        private DataGridView dgvTutores;
    }
}