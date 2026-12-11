using Microsoft.Data.SqlClient;
using System.Data;
using VinkEdu_App.Datos;

namespace VinkEdu_App.Datos
{
    public class D_Reportes
    {
        private const string Union =
            "FROM PERSONAS P " +
            "JOIN INSCRIPCIONES I ON P.id_persona = I.id_persona " +
            "JOIN REGISTRO_HORAS R ON I.id_inscripcion = R.id_inscripcion ";

        private DataTable Consultar(SqlCommand cmd)
        {
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        public DataTable TotalPorPersona()
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand("SELECT P.nombre + ' ' + P.apellido AS persona, SUM(R.horas) AS total_horas " + Union +
                                                  "GROUP BY P.nombre, P.apellido ORDER BY total_horas DESC", con);
            return Consultar(cmd);
        }

        public DataTable PromedioPorPersona()
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand("SELECT P.nombre + ' ' + P.apellido AS persona, AVG(R.horas) AS promedio_por_dia " + Union +
                                                  "GROUP BY P.nombre, P.apellido", con);
            return Consultar(cmd);
        }

        public DataTable CantidadPorTipo()
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand("SELECT T.nombre AS tipo, COUNT(*) AS cantidad " +
                                                  "FROM INSCRIPCIONES I JOIN TIPOS_PARTICIPANTES T ON I.id_tipo = T.id_tipo " +
                                                  "WHERE I.activo = 1 GROUP BY T.nombre", con);
            return Consultar(cmd);
        }

        public DataTable MasDeHoras(decimal minimo)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand("SELECT P.nombre + ' ' + P.apellido AS persona, SUM(R.horas) AS total_horas " + Union +
                                                  "GROUP BY P.nombre, P.apellido HAVING SUM(R.horas) > @minimo", con);
            cmd.Parameters.AddWithValue("@minimo", minimo);
            return Consultar(cmd);
        }
    }
}