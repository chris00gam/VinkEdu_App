using Microsoft.Data.SqlClient;
using VinkEdu_App.Datos;
using VinkEdu_App.Entidades;

namespace VinkEdu_App.Presentacion
{
    public partial class FrmInscripciones : Form
    {
        private readonly D_Inscripcion datos = new D_Inscripcion();
        private int idSeleccionado = 0;
        private bool cargando = true;

        public FrmInscripciones()
        {
            InitializeComponent();
            this.CenterToScreen();
            try
            {
                cboPersona.DisplayMember = "nombre_completo";
                cboPersona.ValueMember = "id_persona";
                cboPersona.DataSource = datos.ListarPersonas();

                cboTipo.DisplayMember = "nombre";
                cboTipo.ValueMember = "id_tipo";
                cboTipo.DataSource = datos.ListarTipos();

                cboEstado.SelectedIndex = 0;
                Cargar();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            cargando = false;
            SugerirMeta();
        }

        private void Cargar()
        {
            dgvInscripciones.DataSource = datos.Listar();
        }

        // Polimorfismo: cada tipo de participante sugiere su propia meta
        private void SugerirMeta()
        {
            if (cargando || cboTipo.SelectedIndex < 0) return;
            Participante participante = Participante.Crear(cboTipo.Text);
            nudMeta.Value = participante.MetaSugerida();
            lblSugerencia.Text = participante.Resumen();
        }

        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            SugerirMeta();
        }

        private void btnInscribir_Click(object sender, EventArgs e)
        {
            if (cboPersona.SelectedIndex < 0 || cboTipo.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione la persona y el tipo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int idPersona = Convert.ToInt32(cboPersona.SelectedValue);
                int idTipo = Convert.ToInt32(cboTipo.SelectedValue);
                datos.Insertar(idPersona, idTipo, nudMeta.Value);
                MessageBox.Show("Inscripción registrada.", "VinkEdu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Cargar();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al inscribir: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvInscripciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvInscripciones.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["id_inscripcion"].Value);
            cboEstado.Text = fila.Cells["estado"].Value.ToString();
        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una inscripción de la lista.", "Estado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                datos.CambiarEstado(idSeleccionado, cboEstado.Text);
                Cargar();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cambiar el estado: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una inscripción de la lista.", "Desactivar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult r = MessageBox.Show("La inscripción dejará de aparecer, pero sus horas se conservan. ¿Continuar?",
                "Eliminación lógica", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No) return;

            try
            {
                datos.Desactivar(idSeleccionado);
                idSeleccionado = 0;
                Cargar();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al desactivar: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}