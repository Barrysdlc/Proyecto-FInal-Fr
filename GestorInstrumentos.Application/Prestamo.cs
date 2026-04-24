using GestorInstrumentos.Domain.Entities;

namespace GestorInstrumentos.Application;

public class Prestamo
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public int InstrumentoId { get; set; }

    // Al quitar los parámetros que no usabas y simplificar, se van los avisos
    public static void RegistrarPrestamo(Instrumento instrumento)
    {
        instrumento.EstaDisponible = false;
        // Aquí irá la lógica de guardar en base de datos más adelante
    }
}