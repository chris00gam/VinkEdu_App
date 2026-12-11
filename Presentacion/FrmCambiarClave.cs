using Microsoft.Data.SqlClient;
using VinkEdu_App.Datos;

namespace VinkEdu_App.Presentacion
{
    public partial class FrmCambiarClave : Form
    {
        private readonly string usuario;

        public FrmCambiarClave(string usuario)
        {
            InitializeComponent();
            this.CenterToScreen();
            this.usuario = usuario;
        }

        private void btnCambiar_Click(object sender, EventArgs e)
        {
            if (txtActual.Text == "" || txtNueva.Text == "" || txtConfirmar.Text == "")
            {
                MessageBox.Show("Complete los tres campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtNueva.Text.Length < 6)
            {
                MessageBox.Show("La nueva contraseña debe tener al menos 6 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtNueva.Text != txtConfirmar.Text)
            {
                MessageBox.Show("La confirmación no coincide.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (new D_Usuario().CambiarClave(usuario, txtActual.Text, txtNueva.Text))
                {
                    MessageBox.Show("Contraseña cambiada correctamente.", "VinkEdu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("La contraseña actual es incorrecta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cambiar la contraseña: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}