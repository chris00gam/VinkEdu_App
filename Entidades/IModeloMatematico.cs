namespace VinkEdu_App.Entidades
{
    // Interfaz: dice QUÉ debe hacer un modelo, no CÓMO
    public interface IModeloMatematico
    {
        double Pendiente { get; }
        double Intercepto { get; }
        double Predecir(double t);
        double DiasParaMeta(double meta);
    }
}