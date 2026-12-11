namespace VinkEdu_App.Entidades
{
   
    public interface IModeloMatematico
    {
        double Pendiente { get; }
        double Intercepto { get; }
        double Predecir(double t);
        double DiasParaMeta(double meta);
    }
}