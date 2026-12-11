using Microsoft.Data.SqlClient;
using VinkEdu_App.Datos;

namespace VinkEdu_App.Presentacion
{
    public partial class FrmReportes : Form
    {
        private readonly D_Reportes datos = new D_Reportes();

        public FrmReportes()
        {
            InitializeComponent();
            this.CenterToScreen();
            try
            {
                dgvTotal.DataSource = datos.TotalPorPersona();
                dgvPromedio.DataSource = datos.PromedioPorPersona();
                dgvTipos.DataSource = datos.CantidadPorTipo();
                nudMinimo.Value = 10;
                dgvMasDe.DataSource = datos.MasDeHoras(nudMinimo.Value);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al generar reportes: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try { dgvMasDe.DataSource = datos.MasDeHoras(nudMinimo.Value); }
            catch (SqlException ex) { MessageBox.Show("Error: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
