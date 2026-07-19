using System;

/// <summary>
/// Representa uno de los 30 asientos de la atracción.
/// </summary>
public class Asiento
{
    // Número identificador del asiento
    public int Numero { get; set; }

    // Indica si el asiento ya fue asignado
    public bool Ocupado { get; set; }

    // Persona que ocupa el asiento; puede ser nula si está disponible
    public Persona? Ocupante { get; set; }

    /// <summary>
    /// Inicializa un asiento como disponible.
    /// </summary>
    public Asiento(int numero)
    {
        Numero = numero;
        Ocupado = false;
        Ocupante = null;
    }
}
