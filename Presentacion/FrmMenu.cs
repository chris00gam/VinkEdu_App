namespace VinkEdu_App.Presentacion
{
    public partial class FrmMenu : Form
    {
        private readonly string usuarioActual;

        public FrmMenu(string usuario)
        {
            InitializeComponent();
            this.CenterToScreen();
            usuarioActual = usuario;
            lblUsuario.Text = "Usuario: " + usuario;
            lblFecha.Text = "   Fecha: " + DateTime.Today.ToString("dd/MM/yyyy");
        }

        private void mnuPersonas_Click(object sender, EventArgs e) { /* new FrmPersonas().ShowDialog(); */ }
        private void mnuTutores_Click(object sender, EventArgs e) { /* new FrmTutores().ShowDialog(); */ }
        private void mnuInscripciones_Click(object sender, EventArgs e) { /* new FrmInscripciones().ShowDialog(); */ }
        private void mnuHoras_Click(object sender, EventArgs e) { /* new FrmHoras().ShowDialog(); */ }
        private void mnuReportes_Click(object sender, EventArgs e) { /* new FrmReportes().ShowDialog(); */ }
        private void mnuCambiarClave_Click(object sender, EventArgs e) { new FrmCambiarClave(usuarioActual).ShowDialog(); }
        private void mnuSalir_Click(object sender, EventArgs e) { Application.Exit(); }

        // Como el login está oculto, al cerrar el menú se cierra toda la app
        private void FrmMenu_FormClosed(object sender, FormClosedEventArgs e) { Application.Exit(); }
    }
}