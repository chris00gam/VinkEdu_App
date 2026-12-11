using Microsoft.Data.SqlClient;
using System.Data;
using VinkEdu_App.Datos;

namespace VinkEdu_App.Datos
{
    public class D_Tutor
    {
        public DataTable Listar()
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand("SELECT id_tutor, ci, nombre, telefono FROM TUTORES ORDER BY nombre", con);
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        public bool Insertar(string ci, string nombre, string telefono)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            con.Open();
            using SqlCommand cmd = new SqlCommand("INSERT INTO TUTORES (ci, nombre, telefono) VALUES (@ci, @nombre, @telefono)", con);
            cmd.Parameters.AddWithValue("@ci", ci);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@telefono", telefono);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}