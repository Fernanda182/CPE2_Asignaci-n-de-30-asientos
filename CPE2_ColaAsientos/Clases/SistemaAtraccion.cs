using System;
using System.Collections.Generic;

/// <summary>
/// Administra la cola de personas y los asientos de la atracción.
/// </summary>
public class SistemaAtraccion
{
    // Cola que almacena a las personas según su orden de llegada
    private Queue<Persona> colaPersonas;

    // Lista que contiene los 30 asientos
    private List<Asiento> asientos;

    // Número que se asignará al siguiente visitante
    private int siguienteTurno;

    /// <summary>
    /// Inicializa la cola, la lista y los 30 asientos.
    /// </summary>
    public SistemaAtraccion()
    {
        // Crear una cola vacía
        colaPersonas = new Queue<Persona>();

        // Crear la lista de asientos
        asientos = new List<Asiento>();

        // El primer turno será el número 1
        siguienteTurno = 1;

        // Crear automáticamente los 30 asientos
        for (int i = 1; i <= 30; i++)
        {
            asientos.Add(new Asiento(i));
        }
    }

    /// <summary>
    /// Registra una persona al final de la cola.
    /// </summary>
    public void RegistrarPersona(string cedula, string nombre)
    {
        // Verificar que los datos sean obligatorios
        if (string.IsNullOrWhiteSpace(cedula) ||
            string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine();
            Console.WriteLine("La cédula y el nombre son obligatorios.");
            return;
        }

        // Verificar si la persona ya está en la cola
        foreach (Persona persona in colaPersonas)
        {
            if (persona.Cedula == cedula)
            {
                Console.WriteLine();
                Console.WriteLine("La persona ya se encuentra registrada.");
                return;
            }
        }

        // Verificar si la persona ya tiene un asiento
        foreach (Asiento asiento in asientos)
        {
            if (asiento.Ocupante != null &&
                asiento.Ocupante.Cedula == cedula)
            {
                Console.WriteLine();
                Console.WriteLine("La persona ya tiene un asiento asignado.");
                return;
            }
        }

        // Verificar que todavía existan asientos disponibles
        if (ContarAsientosOcupados() >= 30)
        {
            Console.WriteLine();
            Console.WriteLine("Los 30 asientos ya fueron asignados.");
            return;
        }

        // Crear la persona con el turno correspondiente
        Persona nuevaPersona =
            new Persona(siguienteTurno, cedula.Trim(), nombre.Trim());

        // Agregar la persona al final de la cola
        colaPersonas.Enqueue(nuevaPersona);

        Console.WriteLine();
        Console.WriteLine("Persona registrada correctamente.");
        Console.WriteLine($"Turno asignado: {siguienteTurno}");

        // Incrementar el turno para el siguiente visitante
        siguienteTurno++;
    }

    /// <summary>
    /// Muestra las personas que continúan en la cola.
    /// </summary>
    public void MostrarCola()
    {
        Console.WriteLine();
        Console.WriteLine("===== PERSONAS EN LA COLA =====");

        // Comprobar si la cola está vacía
        if (colaPersonas.Count == 0)
        {
            Console.WriteLine("No existen personas registradas.");
            return;
        }

        // Recorrer la cola sin eliminar sus elementos
        foreach (Persona persona in colaPersonas)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Turno : {persona.Turno}");
            Console.WriteLine($"Cédula: {persona.Cedula}");
            Console.WriteLine($"Nombre: {persona.Nombre}");
        }

        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Total en espera: {colaPersonas.Count}");
    }

    /// <summary>
    /// Asigna el primer asiento disponible a la primera persona de la cola.
    /// </summary>
    public void AsignarAsiento()
    {
        Console.WriteLine();
        Console.WriteLine("===== ASIGNACIÓN DE ASIENTO =====");

        // Evitar retirar elementos cuando la cola está vacía
        if (colaPersonas.Count == 0)
        {
            Console.WriteLine("No existen personas en la cola.");
            return;
        }

        // Buscar el primer asiento disponible
        Asiento? asientoDisponible = null;

        foreach (Asiento asiento in asientos)
        {
            if (!asiento.Ocupado)
            {
                asientoDisponible = asiento;
                break;
            }
        }

        // Comprobar si todos los asientos están ocupados
        if (asientoDisponible == null)
        {
            Console.WriteLine("No existen asientos disponibles.");
            return;
        }

        // Retirar a la primera persona de la cola
        Persona siguientePersona = colaPersonas.Dequeue();

        // Asignar la persona al asiento
        asientoDisponible.Ocupante = siguientePersona;
        asientoDisponible.Ocupado = true;

        Console.WriteLine("Asiento asignado correctamente.");
        Console.WriteLine($"Asiento: {asientoDisponible.Numero}");
        Console.WriteLine($"Turno  : {siguientePersona.Turno}");
        Console.WriteLine($"Cédula : {siguientePersona.Cedula}");
        Console.WriteLine($"Nombre : {siguientePersona.Nombre}");
    }

    /// <summary>
    /// Muestra el estado de los 30 asientos.
    /// </summary>
    public void MostrarAsientos()
    {
        Console.WriteLine();
        Console.WriteLine("========= ESTADO DE LOS ASIENTOS =========");
        Console.WriteLine();

        // Recorrer todos los asientos
        foreach (Asiento asiento in asientos)
        {
            if (asiento.Ocupado && asiento.Ocupante != null)
            {
                Console.WriteLine(
                    $"Asiento {asiento.Numero:D2}: OCUPADO - " +
                    $"{asiento.Ocupante.Nombre}");
            }
            else
            {
                Console.WriteLine(
                    $"Asiento {asiento.Numero:D2}: DISPONIBLE");
            }
        }

        Console.WriteLine();
        Console.WriteLine(
            $"Asientos ocupados: {ContarAsientosOcupados()}");

        Console.WriteLine(
            $"Asientos disponibles: {30 - ContarAsientosOcupados()}");

        Console.WriteLine(
            $"Personas en espera: {colaPersonas.Count}");
    }

    /// <summary>
    /// Cuenta la cantidad de asientos ocupados.
    /// </summary>
    private int ContarAsientosOcupados()
    {
        int cantidad = 0;

        // Recorrer la lista y contar los asientos ocupados
        foreach (Asiento asiento in asientos)
        {
            if (asiento.Ocupado)
            {
                cantidad++;
            }
        }

        return cantidad;
    }
}
