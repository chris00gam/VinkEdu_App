namespace VinkEdu_App.Entidades
{
    // H(t) = m·t + b por mínimos cuadrados
    public class RegresionLineal : IModeloMatematico
    {
        public double Pendiente { get; private set; }
        public double Intercepto { get; private set; }

        public RegresionLineal(double[] t, double[] h)
        {
            if (t.Length < 2)
                throw new ArgumentException("Se necesitan al menos 2 registros para calcular la tendencia.");

            double pt = t.Average();
            double ph = h.Average();
            double arriba = 0, abajo = 0;

            for (int i = 0; i < t.Length; i++)
            {
                arriba += (t[i] - pt) * (h[i] - ph);
                abajo += (t[i] - pt) * (t[i] - pt);
            }

            if (abajo == 0)
                throw new ArgumentException("Los registros deben ser de días distintos.");

            Pendiente = arriba / abajo;
            Intercepto = ph - Pendiente * pt;
        }

        public double Predecir(double t)
        {
            return Pendiente * t + Intercepto;
        }

        public double DiasParaMeta(double meta)
        {
            return (meta - Intercepto) / Pendiente;
        }
    }
}