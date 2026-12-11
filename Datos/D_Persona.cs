using Microsoft.Data.SqlClient;
using System.Data;
using VinkEdu_App.Entidades;
using VinkEdu_App.Datos;

namespace VinkEdu_App.Datos
{
    public class D_Persona
    {
        private const string Columnas = "id_persona, ci, nombre, apellido, telefono, correo, fecha_nacimiento, antecedentes, fecha_antecedentes, id_tutor, autorizacion_tutor";

        public DataTable Listar()
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand("SELECT " + Columnas + " FROM PERSONAS ORDER BY apellido", con);
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        public DataTable Buscar(string texto)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            con.Open();

            string sql = "SELECT " + Columnas + " FROM PERSONAS WHERE nombre LIKE @t OR apellido LIKE @t OR ci LIKE @t";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@t", "%" + texto + "%");
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        public bool Insertar(E_Persona p)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            string sql = "INSERT INTO PERSONAS (ci, nombre, apellido, telefono, correo, fecha_nacimiento, antecedentes, fecha_antecedentes, id_tutor, autorizacion_tutor) " +
                         "VALUES (@ci, @nombre, @apellido, @telefono, @correo, @fnac, @ant, @fant, @tutor, @aut)";
            using SqlCommand cmd = new SqlCommand(sql, con);
            AgregarParametros(cmd, p);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Actualizar(E_Persona p)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            string sql = "UPDATE PERSONAS SET ci = @ci, nombre = @nombre, apellido = @apellido, telefono = @telefono, correo = @correo, " +
                         "fecha_nacimiento = @fnac, antecedentes = @ant, fecha_antecedentes = @fant, id_tutor = @tutor, autorizacion_tutor = @aut " +
                         "WHERE id_persona = @id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            AgregarParametros(cmd, p);
            cmd.Parameters.AddWithValue("@id", p.IdPersona);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using SqlConnection con = Conexion.ObtenerConexion();
            using SqlCommand cmd = new SqlCommand("DELETE FROM PERSONAS WHERE id_persona = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        // Los datos vacíos se mandan como NULL (DBNull.Value)
        private void AgregarParametros(SqlCommand cmd, E_Persona p)
        {
            cmd.Parameters.AddWithValue("@ci", p.Ci);
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@apellido", p.Apellido);
            cmd.Parameters.AddWithValue("@telefono", (object?)p.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@correo", (object?)p.Correo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fnac", p.FechaNacimiento);
            cmd.Parameters.AddWithValue("@ant", p.Antecedentes);
            cmd.Parameters.AddWithValue("@fant", (object?)p.FechaAntecedentes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tutor", (object?)p.IdTutor ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@aut", p.AutorizacionTutor);
        }
    }
}