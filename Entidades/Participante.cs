namespace VinkEdu_App.Entidades
{
    // Clase abstracta: no se puede crear un "Participante" directo,
    // solo sus hijos: Voluntario, Pasante o Practicante.
    public abstract class Participante
    {
        public abstract string Tipo { get; }
        public abstract decimal MetaSugerida();

        public virtual string Resumen()
        {
            return $"{Tipo}: meta sugerida de {MetaSugerida()} horas";
        }

        // Crea el hijo correcto según el nombre del tipo
        public static Participante Crear(string tipo)
        {
            if (tipo == "Pasante") return new Pasante();
            if (tipo == "Practicante") return new Practicante();
            return new Voluntario();
        }
    }

    public class Voluntario : Participante
    {
        public override string Tipo => "Voluntario";
        public override decimal MetaSugerida() => 100;
    }

    public class Pasante : Participante
    {
        public override string Tipo => "Pasante";
        public override decimal MetaSugerida() => 80;
    }

    public class Practicante : Participante
    {
        public override string Tipo => "Practicante";
        public override decimal MetaSugerida() => 120;
    }
}