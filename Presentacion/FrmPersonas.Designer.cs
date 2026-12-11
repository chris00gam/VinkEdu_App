namespace VinkEdu_App.Presentacion
{
    partial class FrmPersonas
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
            lblCi = new Label();
            txtCi = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblApellido = new Label();
            txtApellido = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblNacimiento = new Label();
            dtpNacimiento = new DateTimePicker();
            lblEdad = new Label();
            chkAntecedentes = new CheckBox();
            dtpAntecedentes = new DateTimePicker();
            grpTutor = new GroupBox();
            chkAutorizacion = new CheckBox();
            cboTutor = new ComboBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            dgvPersonas = new DataGridView();
            errorProvider1 = new ErrorProvider(components);
            grpTutor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();

            // lblCi
            lblCi.AutoSize = true;
            lblCi.Location = new Point(25, 20);
            lblCi.Name = "lblCi";
            lblCi.Size = new Size(21, 15);
            lblCi.TabIndex = 0;
            lblCi.Text = "CI:";

            // txtCi
            txtCi.Location = new Point(25, 38);
            txtCi.Name = "txtCi";
            txtCi.Size = new Size(130, 23);
            txtCi.TabIndex = 1;

            // lblNombre
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(175, 20);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";

            // txtNombre
            txtNombre.Location = new Point(175, 38);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(180, 23);
            txtNombre.TabIndex = 3;

            // lblApellido
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(375, 20);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(54, 15);
            lblApellido.TabIndex = 4;
            lblApellido.Text = "Apellido:";

            // txtApellido
            txtApellido.Location = new Point(375, 38);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(180, 23);
            txtApellido.TabIndex = 5;

            // lblTelefono
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(575, 20);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(56, 15);
            lblTelefono.TabIndex = 6;
            lblTelefono.Text = "Teléfono:";

            // txtTelefono
            txtTelefono.Location = new Point(575, 38);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(130, 23);
            txtTelefono.TabIndex = 7;

            // lblCorreo
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(725, 20);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(46, 15);
            lblCorreo.TabIndex = 8;
            lblCorreo.Text = "Correo:";

            // txtCorreo
            txtCorreo.Location = new Point(725, 38);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(180, 23);
            txtCorreo.TabIndex = 9;

            // lblNacimiento
            lblNacimiento.AutoSize = true;
            lblNacimiento.Location = new Point(25, 75);
            lblNacimiento.Name = "lblNacimiento";
            lblNacimiento.Size = new Size(118, 15);
            lblNacimiento.TabIndex = 10;
            lblNacimiento.Text = "Fecha de nacimiento:";

            // dtpNacimiento
            dtpNacimiento.Format = DateTimePickerFormat.Short;
            dtpNacimiento.Location = new Point(25, 93);
            dtpNacimiento.Name = "dtpNacimiento";
            dtpNacimiento.Size = new Size(130, 23);
            dtpNacimiento.TabIndex = 11;
            dtpNacimiento.ValueChanged += dtpNacimiento_ValueChanged;

            // lblEdad
            lblEdad.AutoSize = true;
            lblEdad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEdad.Location = new Point(175, 96);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(37, 15);
            lblEdad.TabIndex = 12;
            lblEdad.Text = "Edad:";

            // chkAntecedentes
            chkAntecedentes.AutoSize = true;
            chkAntecedentes.Location = new Point(290, 95);
            chkAntecedentes.Name = "chkAntecedentes";
            chkAntecedentes.Size = new Size(218, 19);
            chkAntecedentes.TabIndex = 13;
            chkAntecedentes.Text = "Presentó certificado de antecedentes";
            chkAntecedentes.UseVisualStyleBackColor = true;

            // dtpAntecedentes
            dtpAntecedentes.Format = DateTimePickerFormat.Short;
            dtpAntecedentes.Location = new Point(525, 93);
            dtpAntecedentes.Name = "dtpAntecedentes";
            dtpAntecedentes.Size = new Size(130, 23);
            dtpAntecedentes.TabIndex = 14;

            // grpTutor
            grpTutor.Controls.Add(chkAutorizacion);
            grpTutor.Controls.Add(cboTutor);
            grpTutor.Location = new Point(25, 130);
            grpTutor.Name = "grpTutor";
            grpTutor.Size = new Size(880, 60);
            grpTutor.TabIndex = 15;
            grpTutor.TabStop = false;
            grpTutor.Text = "Datos del tutor (solo menores de edad)";

            // cboTutor
            cboTutor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTutor.FormattingEnabled = true;
            cboTutor.Location = new Point(20, 24);
            cboTutor.Name = "cboTutor";
            cboTutor.Size = new Size(280, 23);
            cboTutor.TabIndex = 0;

            // chkAutorizacion
            chkAutorizacion.AutoSize = true;
            chkAutorizacion.Location = new Point(330, 26);
            chkAutorizacion.Name = "chkAutorizacion";
            chkAutorizacion.Size = new Size(192, 19);
            chkAutorizacion.TabIndex = 1;
            chkAutorizacion.Text = "Autorización del tutor firmada";
            chkAutorizacion.UseVisualStyleBackColor = true;

            // btnNuevo
            btnNuevo.Location = new Point(25, 205);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(100, 30);
            btnNuevo.TabIndex = 16;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;

            // btnGuardar
            btnGuardar.Location = new Point(140, 205);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 30);
            btnGuardar.TabIndex = 17;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;

            // btnEliminar
            btnEliminar.Location = new Point(255, 205);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 30);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;

            // lblBuscar
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(540, 212);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(131, 15);
            lblBuscar.TabIndex = 19;
            lblBuscar.Text = "Buscar por nombre o CI:";

            // txtBuscar
            txtBuscar.Location = new Point(680, 209);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(225, 23);
            txtBuscar.TabIndex = 20;
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            // dgvPersonas
            dgvPersonas.AllowUserToAddRows = false;
            dgvPersonas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonas.Location = new Point(25, 250);
            dgvPersonas.Name = "dgvPersonas";
            dgvPersonas.ReadOnly = true;
            dgvPersonas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonas.Size = new Size(880, 230);
            dgvPersonas.TabIndex = 21;
            dgvPersonas.CellClick += dgvPersonas_CellClick;

            // errorProvider1
            errorProvider1.ContainerControl = this;

            // FrmPersonas
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(930, 500);
            Controls.Add(dgvPersonas);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(grpTutor);
            Controls.Add(dtpAntecedentes);
            Controls.Add(chkAntecedentes);
            Controls.Add(lblEdad);
            Controls.Add(dtpNacimiento);
            Controls.Add(lblNacimiento);
            Controls.Add(txtCorreo);
            Controls.Add(lblCorreo);
            Controls.Add(txtTelefono);
            Controls.Add(lblTelefono);
            Controls.Add(txtApellido);
            Controls.Add(lblApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(txtCi);
            Controls.Add(lblCi);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPersonas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Personas";
            grpTutor.ResumeLayout(false);
            grpTutor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonas).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private Label lblCi;
        private TextBox txtCi;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblApellido;
        private TextBox txtApellido;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblNacimiento;
        private DateTimePicker dtpNacimiento;
        private Label lblEdad;
        private CheckBox chkAntecedentes;
        private DateTimePicker dtpAntecedentes;
        private GroupBox grpTutor;
        private CheckBox chkAutorizacion;
        private ComboBox cboTutor;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private DataGridView dgvPersonas;
        private ErrorProvider errorProvider1;
    }
}