using Microsoft.Data.SqlClient;
using System.Data;
using VinkEdu_App.Datos;
using VinkEdu_App.Entidades;

namespace VinkEdu_App.Presentacion
{
    public partial class FrmPersonas : Form
    {
        private readonly D_Persona datos = new D_Persona();
        private int idSeleccionado = 0;   // 0 = persona nueva

        public FrmPersonas()
        {
            InitializeComponent();
            this.CenterToScreen();
            CargarTutores();
            CargarPersonas();
            MostrarEdad();
        }

        private void CargarPersonas()
        {
            try { dgvPersonas.DataSource = datos.Listar(); }
            catch (SqlException ex) { MessageBox.Show("Error al cargar: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void CargarTutores()
        {
            try
            {
                DataTable dt = new D_Tutor().Listar();
                DataRow fila = dt.NewRow();
                fila["id_tutor"] = 0;
                fila["nombre"] = "(Sin tutor)";
                dt.Rows.InsertAt(fila, 0);
                cboTutor.DisplayMember = "nombre";
                cboTutor.ValueMember = "id_tutor";
                cboTutor.DataSource = dt;
            }
            catch (SqlException ex) { MessageBox.Show("Error al cargar tutores: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // Arma un objeto E_Persona con lo que hay en el formulario
        private E_Persona LeerFormulario()
        {
            int idTutor = Convert.ToInt32(cboTutor.SelectedValue);
            return new E_Persona
            {
                IdPersona = idSeleccionado,
                Ci = txtCi.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Telefono = txtTelefono.Text.Trim() == "" ? null : txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim() == "" ? null : txtCorreo.Text.Trim(),
                FechaNacimiento = dtpNacimiento.Value.Date,
                Antecedentes = chkAntecedentes.Checked,
                FechaAntecedentes = chkAntecedentes.Checked ? dtpAntecedentes.Value.Date : null,
                IdTutor = idTutor == 0 ? null : idTutor,
                AutorizacionTutor = chkAutorizacion.Checked
            };
        }

        private bool Validar(E_Persona p)
        {
            errorProvider1.Clear();
            bool ok = true;

            if (p.Ci == "") { errorProvider1.SetError(txtCi, "El CI es obligatorio"); ok = false; }
            if (p.Nombre == "") { errorProvider1.SetError(txtNombre, "El nombre es obligatorio"); ok = false; }
            if (p.Apellido == "") { errorProvider1.SetError(txtApellido, "El apellido es obligatorio"); ok = false; }
            if (p.FechaNacimiento >= DateTime.Today) { errorProvider1.SetError(dtpNacimiento, "Fecha de nacimiento no válida"); ok = false; }
            if (p.Correo != null && !p.Correo.Contains("@")) { errorProvider1.SetError(txtCorreo, "Correo no válido"); ok = false; }

            // Regla ética: un menor necesita tutor y su autorización firmada
            if (p.EsMenor())
            {
                if (p.IdTutor == null) { errorProvider1.SetError(cboTutor, "Un menor de edad necesita un tutor"); ok = false; }
                if (!p.AutorizacionTutor) { errorProvider1.SetError(chkAutorizacion, "Falta la autorización firmada del tutor"); ok = false; }
            }

            if (!ok)
                MessageBox.Show("Revise los campos marcados.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return ok;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            E_Persona p = LeerFormulario();
            if (!Validar(p)) return;

            try
            {
                bool ok = idSeleccionado == 0 ? datos.Insertar(p) : datos.Actualizar(p);
                if (ok)
                {
                    MessageBox.Show("Datos guardados correctamente.", "VinkEdu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Limpiar();
                    CargarPersonas();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Ya existe una persona con ese CI.", "CI repetido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al guardar: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una persona de la lista.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult r = MessageBox.Show("¿Seguro que desea eliminar a esta persona?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No) return;

            try
            {
                datos.Eliminar(idSeleccionado);
                Limpiar();
                CargarPersonas();
            }
            catch (SqlException ex)
            {
                // 547 = la FK no deja borrar porque tiene inscripciones
                if (ex.Number == 547)
                    MessageBox.Show("No se puede eliminar: tiene inscripciones registradas. Desactive su inscripción.", "Integridad referencial", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al eliminar: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPersonas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvPersonas.Rows[e.RowIndex];

            idSeleccionado = Convert.ToInt32(fila.Cells["id_persona"].Value);
            txtCi.Text = fila.Cells["ci"].Value.ToString();
            txtNombre.Text = fila.Cells["nombre"].Value.ToString();
            txtApellido.Text = fila.Cells["apellido"].Value.ToString();
            txtTelefono.Text = fila.Cells["telefono"].Value.ToString();
            txtCorreo.Text = fila.Cells["correo"].Value.ToString();
            dtpNacimiento.Value = Convert.ToDateTime(fila.Cells["fecha_nacimiento"].Value);
            chkAntecedentes.Checked = Convert.ToBoolean(fila.Cells["antecedentes"].Value);

            object fant = fila.Cells["fecha_antecedentes"].Value;
            dtpAntecedentes.Value = fant == DBNull.Value ? DateTime.Today : Convert.ToDateTime(fant);

            object tutor = fila.Cells["id_tutor"].Value;
            cboTutor.SelectedValue = tutor == DBNull.Value ? 0 : Convert.ToInt32(tutor);
            chkAutorizacion.Checked = Convert.ToBoolean(fila.Cells["autorizacion_tutor"].Value);
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try { dgvPersonas.DataSource = datos.Buscar(txtBuscar.Text.Trim()); }
            catch (SqlException ex) { MessageBox.Show("Error al buscar: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void dtpNacimiento_ValueChanged(object sender, EventArgs e)
        {
            MostrarEdad();
        }

        // Muestra la edad y activa los datos del tutor solo si es menor
        private void MostrarEdad()
        {
            E_Persona p = new E_Persona { FechaNacimiento = dtpNacimiento.Value.Date };
            lblEdad.Text = "Edad: " + p.Edad() + " años";
            grpTutor.Enabled = p.EsMenor();
            if (!p.EsMenor())
            {
                cboTutor.SelectedIndex = cboTutor.Items.Count > 0 ? 0 : -1;
                chkAutorizacion.Checked = false;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            txtCi.Clear(); txtNombre.Clear(); txtApellido.Clear();
            txtTelefono.Clear(); txtCorreo.Clear();
            dtpNacimiento.Value = DateTime.Today.AddYears(-20);
            chkAntecedentes.Checked = false;
            dtpAntecedentes.Value = DateTime.Today;
            chkAutorizacion.Checked = false;
            errorProvider1.Clear();
            MostrarEdad();
        }
    }
}