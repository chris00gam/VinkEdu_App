using Microsoft.Data.SqlClient;
using System.Data;
using VinkEdu_App.Datos;

namespace VinkEdu_App.Datos
{
    public class D_Inscripcion
    {
        private DataTable Consultar(string sql)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand(sql, con);
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        public DataTable Listar()
        {
            return Consultar(
                "SELECT I.id_inscripcion, P.nombre + ' ' + P.apellido AS persona, T.nombre AS tipo, " +
                "I.fecha_inicio, I.meta_horas, I.estado " +
                "FROM INSCRIPCIONES I " +
                "JOIN PERSONAS P ON I.id_persona = P.id_persona " +
                "JOIN TIPOS_PARTICIPANTES T ON I.id_tipo = T.id_tipo " +
                "WHERE I.activo = 1 ORDER BY persona");
        }

        // Para el ComboBox del formulario de horas
        public DataTable ListarActivas()
        {
            return Consultar(
                "SELECT I.id_inscripcion, P.nombre + ' ' + P.apellido + ' - ' + T.nombre AS descripcion, I.meta_horas " +
                "FROM INSCRIPCIONES I " +
                "JOIN PERSONAS P ON I.id_persona = P.id_persona " +
                "JOIN TIPOS_PARTICIPANTES T ON I.id_tipo = T.id_tipo " +
                "WHERE I.activo = 1 AND I.estado = 'Activo' ORDER BY descripcion");
        }

        public DataTable ListarPersonas()
        {
            return Consultar("SELECT id_persona, nombre + ' ' + apellido AS nombre_completo FROM PERSONAS ORDER BY nombre_completo");
        }

        public DataTable ListarTipos()
        {
            return Consultar("SELECT id_tipo, nombre FROM TIPOS_PARTICIPANTES ORDER BY id_tipo");
        }

        public bool Insertar(int idPersona, int idTipo, decimal meta)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand("INSERT INTO INSCRIPCIONES (id_persona, id_tipo, meta_horas) VALUES (@persona, @tipo, @meta)", con);
            cmd.Parameters.AddWithValue("@persona", idPersona);
            cmd.Parameters.AddWithValue("@tipo", idTipo);
            cmd.Parameters.AddWithValue("@meta", meta);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool CambiarEstado(int id, string estado)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand("UPDATE INSCRIPCIONES SET estado = @estado WHERE id_inscripcion = @id", con);
            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        // Eliminación lógica: no se borra, se desactiva
        public bool Desactivar(int id)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand("UPDATE INSCRIPCIONES SET activo = 0 WHERE id_inscripcion = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}