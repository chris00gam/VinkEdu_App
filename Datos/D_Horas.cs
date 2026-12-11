using Microsoft.Data.SqlClient;
using System.Data;
using VinkEdu_App.Entidades;
using VinkEdu_App.Datos;

namespace VinkEdu_App.Datos
{
    public class D_Horas
    {
        public DataTable ListarPorInscripcion(int idInscripcion)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            string sql = "SELECT fecha, horas, actividad FROM REGISTRO_HORAS WHERE id_inscripcion = @id ORDER BY fecha";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", idInscripcion);
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        public bool Insertar(E_RegistroHora r)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            string sql = "INSERT INTO REGISTRO_HORAS (id_inscripcion, fecha, horas, actividad) VALUES (@id, @fecha, @horas, @actividad)";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", r.IdInscripcion);
            cmd.Parameters.AddWithValue("@fecha", r.Fecha);
            cmd.Parameters.AddWithValue("@horas", r.Horas);
            cmd.Parameters.AddWithValue("@actividad", r.Actividad);
            con.Open();

                return cmd.ExecuteNonQuery() > 0;
        }
    }
}