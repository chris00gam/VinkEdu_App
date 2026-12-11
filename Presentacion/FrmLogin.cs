using Microsoft.Data.SqlClient;
using VinkEdu_App.Datos;

namespace VinkEdu_App.Presentacion
{
    public partial class FrmLogin : Form
    {
        private int intentos = 0;

        public FrmLogin()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() == "" || txtClave.Text == "")
            {
                MessageBox.Show("Ingrese usuario y contraseña.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                D_Usuario datos = new D_Usuario();
                if (datos.Login(txtUsuario.Text.Trim(), txtClave.Text))
                {
                    FrmMenu menu = new FrmMenu(txtUsuario.Text.Trim());
                    menu.Show();
                    this.Hide();
                }
                else
                {
                    intentos++;
                    if (intentos >= 3)
                    {
                        MessageBox.Show("Superó los 3 intentos. El sistema se cerrará.", "Acceso bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                    }
                    else
                    {
                        MessageBox.Show($"Usuario o contraseña incorrectos. Le quedan {3 - intentos} intentos.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtClave.Clear();
                        txtClave.Focus();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIngresar_Click_1(object sender, EventArgs e)
        {

        }
    }
}
