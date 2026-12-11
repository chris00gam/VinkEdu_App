using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;
using VinkEdu_App.Datos;
using VinkEdu_App.Entidades;

namespace VinkEdu_App.Presentacion
{
    public partial class FrmHoras : Form
    {
        private readonly D_Horas datosHoras = new D_Horas();
        private readonly List<double> horasRegistradas = new List<double>();
        private bool cargando = true;

        public FrmHoras()
        {
            InitializeComponent();
            this.CenterToScreen();
            try
            {
                cboInscripcion.DisplayMember = "descripcion";
                cboInscripcion.ValueMember = "id_inscripcion";
                cboInscripcion.DataSource = new D_Inscripcion().ListarActivas();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            cargando = false;
            CargarHoras();
        }

        private void cboInscripcion_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarHoras();
        }

        private void CargarHoras()
        {
            if (cargando || cboInscripcion.SelectedIndex < 0) return;

            int id = Convert.ToInt32(cboInscripcion.SelectedValue);
            DataRowView seleccion = (DataRowView)cboInscripcion.SelectedItem!;
            double meta = Convert.ToDouble(seleccion["meta_horas"]);

            DataTable dt = datosHoras.ListarPorInscripcion(id);
            dgvHoras.DataSource = dt;

            horasRegistradas.Clear();
            List<double> t = new List<double>();
            List<double> h = new List<double>();
            double total = 0;
            DateTime primera = dt.Rows.Count > 0 ? Convert.ToDateTime(dt.Rows[0]["fecha"]) : DateTime.Today;

            foreach (DataRow fila in dt.Rows)
            {
                double horas = Convert.ToDouble(fila["horas"]);
                horasRegistradas.Add(horas);
                total += horas;
                t.Add((Convert.ToDateTime(fila["fecha"]) - primera).TotalDays);
                h.Add(total);
            }

            double porcentaje = total / meta * 100;
            lblProgreso.Text = $"Acumulado: {total} de {meta} horas ({porcentaje:F0}%)";
            progressBar1.Value = (int)Math.Min(100, porcentaje);

            try
            {
                IModeloMatematico modelo = new RegresionLineal(t.ToArray(), h.ToArray());
                lblRitmo.Text = $"H(t) = {modelo.Pendiente:F3}t + {modelo.Intercepto:F2}   (ritmo: {modelo.Pendiente:F2} horas por día)";

                if (total >= meta)
                    lblPrediccion.Text = "¡Meta cumplida! Puede recibir su certificado.";
                else if (modelo.Pendiente <= 0)
                    lblPrediccion.Text = "No se puede predecir: no está sumando horas.";
                else
                {
                    double dias = modelo.DiasParaMeta(meta);
                    lblPrediccion.Text = $"A este ritmo llega a la meta aprox. el {primera.AddDays(dias):dd/MM/yyyy}";
                }
            }
            catch (ArgumentException ex)
            {
                lblRitmo.Text = ex.Message;
                lblPrediccion.Text = "";
            }
        }

        private bool EsFueraDeLoNormal(double horas, out double umbral)
        {
            umbral = 0;
            if (horasRegistradas.Count < 3) return false;
            double promedio = horasRegistradas.Average();
            double suma = 0;
            foreach (double x in horasRegistradas) suma += (x - promedio) * (x - promedio);
            double desviacion = Math.Sqrt(suma / horasRegistradas.Count);
            umbral = promedio + 1.5 * desviacion;
            return desviacion > 0 && horas > umbral;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            try
            {
                if (cboInscripcion.SelectedIndex < 0)
                    throw new ArgumentException("Seleccione una inscripción.");

                string sep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
                string texto = txtHoras.Text.Trim().Replace(".", sep).Replace(",", sep);

                if (!double.TryParse(texto, out double horas))
                {
                    errorProvider1.SetError(txtHoras, "Solo números");
                    throw new ArgumentException("Las horas deben ser un número. Ejemplo: 2,5");
                }
                if (horas <= 0 || horas > 12)
                {
                    errorProvider1.SetError(txtHoras, "Entre 0 y 12");
                    throw new ArgumentException("Las horas deben ser mayores a 0 y como máximo 12 por día.");
                }
                if (txtActividad.Text.Trim() == "")
                {
                    errorProvider1.SetError(txtActividad, "Obligatorio");
                    throw new ArgumentException("Escriba la actividad realizada.");
                }
                if (dtpFecha.Value.Date > DateTime.Today)
                    throw new ArgumentException("No se pueden registrar horas de días futuros.");

                if (EsFueraDeLoNormal(horas, out double umbral))
                {
                    DialogResult r = MessageBox.Show(
                        $"Este registro ({horas} h) supera el umbral normal de esta persona ({umbral:F2} h).\n¿Desea guardarlo igual?",
                        "Alerta del modelo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (r == DialogResult.No) return;
                }

                E_RegistroHora registro = new E_RegistroHora
                {
                    IdInscripcion = Convert.ToInt32(cboInscripcion.SelectedValue),
                    Fecha = dtpFecha.Value.Date,
                    Horas = (decimal)horas,
                    Actividad = txtActividad.Text.Trim()
                };
                datosHoras.Insertar(registro);

                MessageBox.Show("Horas registradas.", "VinkEdu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHoras.Clear();
                txtActividad.Clear();
                CargarHoras();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}