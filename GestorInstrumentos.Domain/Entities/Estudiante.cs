namespace GestorInstrumentos.Domain.Entities
{
    public class Estudiante : Persona
    {
        public string Matricula { get; set; } = string.Empty;
        public string Carrera { get; set; } = string.Empty;
    }
}