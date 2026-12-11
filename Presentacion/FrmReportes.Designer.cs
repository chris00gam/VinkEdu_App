namespace VinkEdu_App.Presentacion
{
    partial class FrmReportes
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
            tabControl1 = new TabControl();
            tabTotal = new TabPage();
            dgvTotal = new DataGridView();
            tabPromedio = new TabPage();
            dgvPromedio = new DataGridView();
            tabTipos = new TabPage();
            dgvTipos = new DataGridView();
            tabMasDe = new TabPage();
            dgvMasDe = new DataGridView();
            lblMinimo = new Label();
            nudMinimo = new NumericUpDown();
            btnFiltrar = new Button();
            tabControl1.SuspendLayout();
            tabTotal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTotal).BeginInit();
            tabPromedio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPromedio).BeginInit();
            tabTipos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTipos).BeginInit();
            tabMasDe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMasDe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinimo).BeginInit();
            SuspendLayout();

            // tabControl1
            tabControl1.Controls.Add(tabTotal);
            tabControl1.Controls.Add(tabPromedio);
            tabControl1.Controls.Add(tabTipos);
            tabControl1.Controls.Add(tabMasDe);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(750, 420);
            tabControl1.TabIndex = 0;

            // tabTotal
            tabTotal.Controls.Add(dgvTotal);
            tabTotal.Location = new Point(4, 24);
            tabTotal.Name = "tabTotal";
            tabTotal.Padding = new Padding(3);
            tabTotal.Size = new Size(742, 392);
            tabTotal.TabIndex = 0;
            tabTotal.Text = "Total de horas";
            tabTotal.UseVisualStyleBackColor = true;

            // dgvTotal
            dgvTotal.AllowUserToAddRows = false;
            dgvTotal.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTotal.Dock = DockStyle.Fill;
            dgvTotal.Location = new Point(3, 3);
            dgvTotal.Name = "dgvTotal";
            dgvTotal.ReadOnly = true;
            dgvTotal.Size = new Size(736, 386);
            dgvTotal.TabIndex = 0;

            // tabPromedio
            tabPromedio.Controls.Add(dgvPromedio);
            tabPromedio.Location = new Point(4, 24);
            tabPromedio.Name = "tabPromedio";
            tabPromedio.Padding = new Padding(3);
            tabPromedio.Size = new Size(742, 392);
            tabPromedio.TabIndex = 1;
            tabPromedio.Text = "Promedio";
            tabPromedio.UseVisualStyleBackColor = true;

            // dgvPromedio
            dgvPromedio.AllowUserToAddRows = false;
            dgvPromedio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPromedio.Dock = DockStyle.Fill;
            dgvPromedio.Location = new Point(3, 3);
            dgvPromedio.Name = "dgvPromedio";
            dgvPromedio.ReadOnly = true;
            dgvPromedio.Size = new Size(736, 386);
            dgvPromedio.TabIndex = 0;

            // tabTipos
            tabTipos.Controls.Add(dgvTipos);
            tabTipos.Location = new Point(4, 24);
            tabTipos.Name = "tabTipos";
            tabTipos.Padding = new Padding(3);
            tabTipos.Size = new Size(742, 392);
            tabTipos.TabIndex = 2;
            tabTipos.Text = "Por tipo";
            tabTipos.UseVisualStyleBackColor = true;

            // dgvTipos
            dgvTipos.AllowUserToAddRows = false;
            dgvTipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTipos.Dock = DockStyle.Fill;
            dgvTipos.Location = new Point(3, 3);
            dgvTipos.Name = "dgvTipos";
            dgvTipos.ReadOnly = true;
            dgvTipos.Size = new Size(736, 386);
            dgvTipos.TabIndex = 0;

            // tabMasDe
            tabMasDe.Controls.Add(btnFiltrar);
            tabMasDe.Controls.Add(nudMinimo);
            tabMasDe.Controls.Add(lblMinimo);
            tabMasDe.Controls.Add(dgvMasDe);
            tabMasDe.Location = new Point(4, 24);
            tabMasDe.Name = "tabMasDe";
            tabMasDe.Padding = new Padding(3);
            tabMasDe.Size = new Size(742, 392);
            tabMasDe.TabIndex = 3;
            tabMasDe.Text = "Más de X horas";
            tabMasDe.UseVisualStyleBackColor = true;

            // lblMinimo
            lblMinimo.AutoSize = true;
            lblMinimo.Location = new Point(15, 16);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(92, 15);
            lblMinimo.TabIndex = 0;
            lblMinimo.Text = "Mínimo de horas:";

            // nudMinimo
            nudMinimo.Location = new Point(115, 14);
            nudMinimo.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudMinimo.Name = "nudMinimo";
            nudMinimo.Size = new Size(90, 23);
            nudMinimo.TabIndex = 1;

            // btnFiltrar
            btnFiltrar.Location = new Point(220, 12);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(90, 26);
            btnFiltrar.TabIndex = 2;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;

            // dgvMasDe
            dgvMasDe.AllowUserToAddRows = false;
            dgvMasDe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMasDe.Dock = DockStyle.Bottom;
            dgvMasDe.Location = new Point(3, 49);
            dgvMasDe.Name = "dgvMasDe";
            dgvMasDe.ReadOnly = true;
            dgvMasDe.Size = new Size(736, 340);
            dgvMasDe.TabIndex = 3;

            // FrmReportes
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(750, 420);
            Controls.Add(tabControl1);
            Name = "FrmReportes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reportes del Sistema";
            tabControl1.ResumeLayout(false);
            tabTotal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTotal).EndInit();
            tabPromedio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPromedio).EndInit();
            tabTipos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTipos).EndInit();
            tabMasDe.ResumeLayout(false);
            tabMasDe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMasDe).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinimo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabTotal;
        private DataGridView dgvTotal;
        private TabPage tabPromedio;
        private DataGridView dgvPromedio;
        private TabPage tabTipos;
        private DataGridView dgvTipos;
        private TabPage tabMasDe;
        private DataGridView dgvMasDe;
        private Label lblMinimo;
        private NumericUpDown nudMinimo;
        private Button btnFiltrar;
    }
}