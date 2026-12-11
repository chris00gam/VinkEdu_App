using System;
namespace VinkEdu.Entidades
{
    public class E_Persona
    {
        public int IdPersona { get; set; }
        public string Ci { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public bool Antecedentes { get; set; }
        public DateTime? FechaAntecedentes { get; set; }
        public int? IdTutor { get; set; }
        public bool AutorizacionTutor { get; set; }

        // Calcula la edad con la fecha de nacimiento
        public int Edad()
        {
            int edad = DateTime.Today.Year - FechaNacimiento.Year;
            if (FechaNacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;
            return edad;
        }

        public bool EsMenor()
        {
            return Edad() < 18;
        }
    }
}
using System.Collections.Generic;
using System.Text;

namespace VinkEdu_App.Entidades
{
    internal class E_Persona
    {
    }
}
