using Microsoft.Data.SqlClient;
using VinkEdu_App.Datos;

namespace VinkEdu_App.Presentacion
{
    public partial class FrmTutores : Form
    {
        private readonly D_Tutor datos = new D_Tutor();

        public FrmTutores()
        {
            InitializeComponent();
            this.CenterToScreen();
            Cargar();
        }

        private void Cargar()
        {
            try { dgvTutores.DataSource = datos.Listar(); }
            catch (SqlException ex) { MessageBox.Show("Error al cargar: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtCi.Text.Trim() == "" || txtNombre.Text.Trim() == "" || txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Complete CI, nombre y teléfono del tutor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                datos.Insertar(txtCi.Text.Trim(), txtNombre.Text.Trim(), txtTelefono.Text.Trim());
                MessageBox.Show("Tutor registrado.", "VinkEdu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCi.Clear(); txtNombre.Clear(); txtTelefono.Clear();
                Cargar();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Ya existe un tutor con ese CI.", "CI repetido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al guardar: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}