namespace VinkEdu_App.Presentacion
{
    partial class FrmHoras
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
            components = new System.ComponentModel.Container();
            lblInscripcion = new Label();
            cboInscripcion = new ComboBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblHoras = new Label();
            txtHoras = new TextBox();
            lblActividad = new Label();
            txtActividad = new TextBox();
            btnRegistrar = new Button();
            dgvHoras = new DataGridView();
            lblProgreso = new Label();
            progressBar1 = new ProgressBar();
            lblRitmo = new Label();
            lblPrediccion = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)dgvHoras).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();

            // lblInscripcion
            lblInscripcion.AutoSize = true;
            lblInscripcion.Location = new Point(25, 20);
            lblInscripcion.Name = "lblInscripcion";
            lblInscripcion.Size = new Size(68, 15);
            lblInscripcion.TabIndex = 0;
            lblInscripcion.Text = "Inscripción:";

            // cboInscripcion
            cboInscripcion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboInscripcion.FormattingEnabled = true;
            cboInscripcion.Location = new Point(25, 38);
            cboInscripcion.Name = "cboInscripcion";
            cboInscripcion.Size = new Size(340, 23);
            cboInscripcion.TabIndex = 1;
            cboInscripcion.SelectedIndexChanged += cboInscripcion_SelectedIndexChanged;

            // lblFecha
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(385, 20);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 15);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha:";

            // dtpFecha
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(385, 38);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(120, 23);
            dtpFecha.TabIndex = 3;

            // lblHoras
            lblHoras.AutoSize = true;
            lblHoras.Location = new Point(525, 20);
            lblHoras.Name = "lblHoras";
            lblHoras.Size = new Size(41, 15);
            lblHoras.TabIndex = 4;
            lblHoras.Text = "Horas:";

            // txtHoras
            txtHoras.Location = new Point(525, 38);
            txtHoras.Name = "txtHoras";
            txtHoras.Size = new Size(90, 23);
            txtHoras.TabIndex = 5;

            // lblActividad
            lblActividad.AutoSize = true;
            lblActividad.Location = new Point(25, 75);
            lblActividad.Name = "lblActividad";
            lblActividad.Size = new Size(116, 15);
            lblActividad.TabIndex = 6;
            lblActividad.Text = "Actividad realizada:";

            // txtActividad
            txtActividad.Location = new Point(25, 93);
            txtActividad.Name = "txtActividad";
            txtActividad.Size = new Size(440, 23);
            txtActividad.TabIndex = 7;

            // btnRegistrar
            btnRegistrar.Location = new Point(485, 90);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(130, 28);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar horas";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;

            // dgvHoras
            dgvHoras.AllowUserToAddRows = false;
            dgvHoras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoras.Location = new Point(25, 135);
            dgvHoras.Name = "dgvHoras";
            dgvHoras.ReadOnly = true;
            dgvHoras.Size = new Size(590, 190);
            dgvHoras.TabIndex = 9;

            // lblProgreso
            lblProgreso.AutoSize = true;
            lblProgreso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProgreso.Location = new Point(25, 340);
            lblProgreso.Name = "lblProgreso";
            lblProgreso.Size = new Size(0, 15);
            lblProgreso.TabIndex = 10;

            // progressBar1
            progressBar1.Location = new Point(25, 360);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(590, 22);
            progressBar1.TabIndex = 11;

            // lblRitmo
            lblRitmo.AutoSize = true;
            lblRitmo.ForeColor = Color.DarkBlue;
            lblRitmo.Location = new Point(25, 392);
            lblRitmo.Name = "lblRitmo";
            lblRitmo.Size = new Size(0, 15);
            lblRitmo.TabIndex = 12;

            // lblPrediccion
            lblPrediccion.AutoSize = true;
            lblPrediccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrediccion.ForeColor = Color.DarkGreen;
            lblPrediccion.Location = new Point(25, 415);
            lblPrediccion.Name = "lblPrediccion";
            lblPrediccion.Size = new Size(0, 15);
            lblPrediccion.TabIndex = 13;

            // errorProvider1
            errorProvider1.ContainerControl = this;

            // FrmHoras
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 450);
            Controls.Add(lblPrediccion);
            Controls.Add(lblRitmo);
            Controls.Add(progressBar1);
            Controls.Add(lblProgreso);
            Controls.Add(dgvHoras);
            Controls.Add(btnRegistrar);
            Controls.Add(txtActividad);
            Controls.Add(lblActividad);
            Controls.Add(txtHoras);
            Controls.Add(lblHoras);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(cboInscripcion);
            Controls.Add(lblInscripcion);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmHoras";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de Horas y Modelo Matemático";
            ((System.ComponentModel.ISupportInitialize)dgvHoras).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInscripcion;
        private ComboBox cboInscripcion;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblHoras;
        private TextBox txtHoras;
        private Label lblActividad;
        private TextBox txtActividad;
        private Button btnRegistrar;
        private DataGridView dgvHoras;
        private Label lblProgreso;
        private ProgressBar progressBar1;
        private Label lblRitmo;
        private Label lblPrediccion;
        private ErrorProvider errorProvider1;
    }
}