namespace VinkEdu_App.Presentacion
{
    partial class FrmCambiarClave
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
            lblActual = new Label();
            txtActual = new TextBox();
            lblNueva = new Label();
            txtNueva = new TextBox();
            lblConfirmar = new Label();
            txtConfirmar = new TextBox();
            btnCambiar = new Button();
            SuspendLayout();

            lblActual.AutoSize = true;
            lblActual.Location = new Point(40, 25);
            lblActual.Name = "lblActual";
            lblActual.Size = new Size(106, 15);
            lblActual.TabIndex = 0;
            lblActual.Text = "Contraseña actual";

            txtActual.Location = new Point(40, 45);
            txtActual.Name = "txtActual";
            txtActual.PasswordChar = '*';
            txtActual.Size = new Size(220, 23);
            txtActual.TabIndex = 1;

            lblNueva.AutoSize = true;
            lblNueva.Location = new Point(40, 80);
            lblNueva.Name = "lblNueva";
            lblNueva.Size = new Size(41, 15);
            lblNueva.TabIndex = 2;
            lblNueva.Text = "Nueva";

            txtNueva.Location = new Point(40, 100);
            txtNueva.Name = "txtNueva";
            txtNueva.PasswordChar = '*';
            txtNueva.Size = new Size(220, 23);
            txtNueva.TabIndex = 3;

            lblConfirmar.AutoSize = true;
            lblConfirmar.Location = new Point(40, 135);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(61, 15);
            lblConfirmar.TabIndex = 4;
            lblConfirmar.Text = "Confirmar";

            txtConfirmar.Location = new Point(40, 155);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.PasswordChar = '*';
            txtConfirmar.Size = new Size(220, 23);
            txtConfirmar.TabIndex = 5;

            btnCambiar.Location = new Point(40, 195);
            btnCambiar.Name = "btnCambiar";
            btnCambiar.Size = new Size(220, 32);
            btnCambiar.TabIndex = 6;
            btnCambiar.Text = "Cambiar contraseña";
            btnCambiar.UseVisualStyleBackColor = true;
            btnCambiar.Click += btnCambiar_Click;

            AcceptButton = btnCambiar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 250);
            Controls.Add(btnCambiar);
            Controls.Add(txtConfirmar);
            Controls.Add(lblConfirmar);
            Controls.Add(txtNueva);
            Controls.Add(lblNueva);
            Controls.Add(txtActual);
            Controls.Add(lblActual);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmCambiarClave";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cambiar contraseña";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblActual;
        private TextBox txtActual;
        private Label lblNueva;
        private TextBox txtNueva;
        private Label lblConfirmar;
        private TextBox txtConfirmar;
        private Button btnCambiar;
    }
}