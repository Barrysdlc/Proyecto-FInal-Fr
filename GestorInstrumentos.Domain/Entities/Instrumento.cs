namespace GestorInstrumentos.Domain.Entities;

public class Instrumento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool EstaDisponible { get; set; } = true; // Propiedad necesaria para Prestamo.cs
}