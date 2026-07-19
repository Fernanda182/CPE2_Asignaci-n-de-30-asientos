// ------------------------------------------------------------
// Asignatura: Estructura de Datos
// Práctica N.° 2
// Sistema de asignación de 30 asientos mediante una cola FIFO
// Autor: Fernanda Vaca
// ------------------------------------------------------------

using System;

/// <summary>
/// Contiene el punto de inicio de la aplicación.
/// </summary>
public class Program
{
    /// <summary>
    /// Método principal desde donde comienza la ejecución.
    /// </summary>
    public static void Main(string[] args)
    {
        // Cambiar el título de la consola
        Console.Title = "Sistema de Asignación de 30 Asientos";

        // Crear el objeto principal del sistema
        SistemaAtraccion sistema = new SistemaAtraccion();

        // Variable que almacena la opción seleccionada
        int opcion;

        do
        {
            // Limpiar la consola antes de mostrar el menú
            Console.Clear();

            Console.WriteLine("=========================================");
            Console.WriteLine(" SISTEMA DE ASIGNACIÓN DE 30 ASIENTOS");
            Console.WriteLine("=========================================");
            Console.WriteLine("1. Registrar persona");
            Console.WriteLine("2. Mostrar cola");
            Console.WriteLine("3. Asignar asiento");
            Console.WriteLine("4. Mostrar asientos");
            Console.WriteLine("0. Salir");
            Console.WriteLine();

            Console.Write("Seleccione una opción: ");

            // Validar que la opción sea numérica
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine();
                Console.WriteLine("Debe ingresar una opción numérica.");
                Console.WriteLine(
                    "Presione una tecla para continuar...");
                Console.ReadKey();
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese la cédula: ");
                    string cedula = Console.ReadLine() ?? "";

                    Console.Write("Ingrese el nombre: ");
                    string nombre = Console.ReadLine() ?? "";

                    // Registrar a la persona en la cola
                    sistema.RegistrarPersona(cedula, nombre);

                    PausarPrograma();
                    break;

                case 2:
                    // Mostrar las personas que siguen esperando
                    sistema.MostrarCola();

                    PausarPrograma();
                    break;

                case 3:
                    // Asignar un asiento a la primera persona
                    sistema.AsignarAsiento();

                    PausarPrograma();
                    break;

                case 4:
                    // Mostrar el reporte de los 30 asientos
                    sistema.MostrarAsientos();

                    PausarPrograma();
                    break;

                case 0:
                    Console.WriteLine();
                    Console.WriteLine(
                        "Gracias por utilizar el sistema.");
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine("Opción no válida.");

                    PausarPrograma();
                    break;
            }

        } while (opcion != 0);
    }

    /// <summary>
    /// Detiene temporalmente el programa antes de volver al menú.
    /// </summary>
    private static void PausarPrograma()
    {
        Console.WriteLine();
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadKey();
    }
}