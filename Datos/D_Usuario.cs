using Microsoft.Data.SqlClient;
using System.Data;
using VinkEdu_App.Datos;

namespace VinkEdu_App.Datos
{
    public class D_Usuario
    {
        public bool Login(string usuario, string clave)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            string sql = "SELECT id_usuario FROM USUARIOS WHERE usuario = @usuario AND clave = @clave";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@clave", clave);
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt.Rows.Count == 1;
        }

        public bool CambiarClave(string usuario, string actual, string nueva)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            string sql = "UPDATE USUARIOS SET clave = @nueva WHERE usuario = @usuario AND clave = @actual";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nueva", nueva);
            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@actual", actual);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}