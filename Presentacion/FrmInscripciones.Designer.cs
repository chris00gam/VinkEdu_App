namespace VinkEdu_App.Presentacion
{
    partial class FrmInscripciones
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
            lblPersona = new Label();
            cboPersona = new ComboBox();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblMeta = new Label();
            nudMeta = new NumericUpDown();
            lblSugerencia = new Label();
            btnInscribir = new Button();
            dgvInscripciones = new DataGridView();
            lblEstado = new Label();
            cboEstado = new ComboBox();
            btnCambiarEstado = new Button();
            btnDesactivar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMeta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInscripciones).BeginInit();
            SuspendLayout();

            // lblPersona
            lblPersona.AutoSize = true;
            lblPersona.Location = new Point(25, 20);
            lblPersona.Name = "lblPersona";
            lblPersona.Size = new Size(52, 15);
            lblPersona.TabIndex = 0;
            lblPersona.Text = "Persona:";

            // cboPersona
            cboPersona.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPersona.FormattingEnabled = true;
            cboPersona.Location = new Point(25, 38);
            cboPersona.Name = "cboPersona";
            cboPersona.Size = new Size(250, 23);
            cboPersona.TabIndex = 1;

            // lblTipo
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(295, 20);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(34, 15);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo:";

            // cboTipo
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(295, 38);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(180, 23);
            cboTipo.TabIndex = 3;
            cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;

            // lblMeta
            lblMeta.AutoSize = true;
            lblMeta.Location = new Point(495, 20);
            lblMeta.Name = "lblMeta";
            lblMeta.Size = new Size(69, 15);
            lblMeta.TabIndex = 4;
            lblMeta.Text = "Meta horas:";

            // nudMeta
            nudMeta.DecimalPlaces = 2;
            nudMeta.Location = new Point(495, 38);
            nudMeta.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudMeta.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMeta.Name = "nudMeta";
            nudMeta.Size = new Size(110, 23);
            nudMeta.TabIndex = 5;
            nudMeta.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // btnInscribir
            btnInscribir.Location = new Point(625, 35);
            btnInscribir.Name = "btnInscribir";
            btnInscribir.Size = new Size(120, 28);
            btnInscribir.TabIndex = 6;
            btnInscribir.Text = "Inscribir";
            btnInscribir.UseVisualStyleBackColor = true;
            btnInscribir.Click += btnInscribir_Click;

            // lblSugerencia
            lblSugerencia.AutoSize = true;
            lblSugerencia.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSugerencia.ForeColor = Color.DarkSlateBlue;
            lblSugerencia.Location = new Point(25, 72);
            lblSugerencia.Name = "lblSugerencia";
            lblSugerencia.Size = new Size(0, 15);
            lblSugerencia.TabIndex = 7;

            // dgvInscripciones
            dgvInscripciones.AllowUserToAddRows = false;
            dgvInscripciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInscripciones.Location = new Point(25, 100);
            dgvInscripciones.Name = "dgvInscripciones";
            dgvInscripciones.ReadOnly = true;
            dgvInscripciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInscripciones.Size = new Size(720, 230);
            dgvInscripciones.TabIndex = 8;
            dgvInscripciones.CellClick += dgvInscripciones_CellClick;

            // lblEstado
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(25, 352);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 9;
            lblEstado.Text = "Estado:";

            // cboEstado
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FormattingEnabled = true;
            cboEstado.Items.AddRange(new object[] { "Activo", "Finalizado", "Retirado" });
            cboEstado.Location = new Point(80, 349);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(150, 23);
            cboEstado.TabIndex = 10;

            // btnCambiarEstado
            btnCambiarEstado.Location = new Point(245, 346);
            btnCambiarEstado.Name = "btnCambiarEstado";
            btnCambiarEstado.Size = new Size(130, 28);
            btnCambiarEstado.TabIndex = 11;
            btnCambiarEstado.Text = "Cambiar estado";
            btnCambiarEstado.UseVisualStyleBackColor = true;
            btnCambiarEstado.Click += btnCambiarEstado_Click;

            // btnDesactivar
            btnDesactivar.Location = new Point(585, 346);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(160, 28);
            btnDesactivar.TabIndex = 12;
            btnDesactivar.Text = "Desactivar inscripción";
            btnDesactivar.UseVisualStyleBackColor = true;
            btnDesactivar.Click += btnDesactivar_Click;

            // FrmInscripciones
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(770, 395);
            Controls.Add(btnDesactivar);
            Controls.Add(btnCambiarEstado);
            Controls.Add(cboEstado);
            Controls.Add(lblEstado);
            Controls.Add(dgvInscripciones);
            Controls.Add(lblSugerencia);
            Controls.Add(btnInscribir);
            Controls.Add(nudMeta);
            Controls.Add(lblMeta);
            Controls.Add(cboTipo);
            Controls.Add(lblTipo);
            Controls.Add(cboPersona);
            Controls.Add(lblPersona);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmInscripciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Inscripciones";
            ((System.ComponentModel.ISupportInitialize)nudMeta).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInscripciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPersona;
        private ComboBox cboPersona;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblMeta;
        private NumericUpDown nudMeta;
        private Label lblSugerencia;
        private Button btnInscribir;
        private DataGridView dgvInscripciones;
        private Label lblEstado;
        private ComboBox cboEstado;
        private Button btnCambiarEstado;
        private Button btnDesactivar;
    }
}