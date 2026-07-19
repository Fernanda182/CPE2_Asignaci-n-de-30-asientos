using System;

/// <summary>
/// Representa a una persona que espera la asignación de un asiento.
/// </summary>
public class Persona
{
    // Número de turno asignado a la persona
    public int Turno { get; set; }

    // Número de cédula de la persona
    public string Cedula { get; set; }

    // Nombre completo de la persona
    public string Nombre { get; set; }

    /// <summary>
    /// Inicializa los datos de una persona.
    /// </summary>
    public Persona(int turno, string cedula, string nombre)
    {
        Turno = turno;
        Cedula = cedula;
        Nombre = nombre;
    }
}