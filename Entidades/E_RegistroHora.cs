namespace VinkEdu_App.Entidades
{
    public class E_RegistroHora
    {
        public int IdInscripcion { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Horas { get; set; }
        public string Actividad { get; set; } = "";
    }
}