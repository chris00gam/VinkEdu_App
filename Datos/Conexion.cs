using Microsoft.Data.SqlClient;

namespace VinkEdu_App.Datos
{
    public static class Conexion
    {
        private const string Cadena =
            "Server=LAPTOP-EJO6IT7G;" +
            "Database=VinkEduDB;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(Cadena);
        }
    }
}