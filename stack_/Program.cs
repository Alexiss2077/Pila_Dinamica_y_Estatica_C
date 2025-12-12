using System;   
using stack_;
using System.Collections.Generic;

namespace stack_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            stack_ miPila = null!; // Variable para almacenar la pila (sea estática o dinámica)
            bool pilaCreada = false;

            // ---------------------------------------------------------
            // PASO 1: SELECCIONAR TIPO DE ESTRUCTURA
            // ---------------------------------------------------------
            while (!pilaCreada)
            {
                Console.Clear();
                Console.WriteLine("=== BIENVENIDO AL SISTEMA DE PILAS ===");
                Console.WriteLine("Seleccione el tipo de estructura a utilizar:");
                Console.WriteLine("1. Pila Estática (Arreglo con límite)");
                Console.WriteLine("2. Pila Dinámica (Lista enlazada, memoria infinita)");
                Console.Write("Opción: ");

                string? opcionTipo = Console.ReadLine();

                try
                {
                    if (opcionTipo == "1")
                    {
                        Console.Write("\nIngrese el tamaño máximo de la pila: ");
                        int tamano = int.Parse(Console.ReadLine() ?? "0");
                        miPila = new stack_(tamano); // Constructor Estático
                        pilaCreada = true;
                        Console.WriteLine($"\n>> Pila ESTÁTICA de tamaño {tamano} creada exitosamente.");
                    }
                    else if (opcionTipo == "2")
                    {
                        miPila = new stack_(); // Constructor Dinámico
                        pilaCreada = true;
                        Console.WriteLine("\n>> Pila DINÁMICA creada exitosamente.");
                    }
                    else
                    {
                        Console.WriteLine("Opción no válida.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError al crear la pila: {ex.Message}");
                }

                if (pilaCreada)
                {
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Intente de nuevo. Presione una tecla...");
                    Console.ReadKey();
                }
            }

            // ---------------------------------------------------------
            // PASO 2: MENÚ DE OPERACIONES
            // ---------------------------------------------------------
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ DE OPERACIONES ===");
                Console.WriteLine("1. Push (Agregar número)");
                Console.WriteLine("2. Pop (Sacar número)");
                Console.WriteLine("3. Peek (Ver cima sin sacar)");
                Console.WriteLine("4. Count (Contar elementos)");
                Console.WriteLine("5. IsEmpty (¿Está vacía?)");
                Console.WriteLine("6. Clear (Vaciar pila)");
                Console.WriteLine("7. Ver toda la pila (ToString)");
                Console.WriteLine("8. Salir");
                Console.WriteLine("---------------------------");
                Console.Write("Seleccione una opción: ");

                string? opcion = Console.ReadLine();

                try
                {
                    switch (opcion)
                    {
                        case "1": // Push
                            Console.Write("\nIngrese el número entero a agregar: ");
                            int valor = int.Parse(Console.ReadLine() ?? "0");

                            // Creamos el Nodo y lo mandamos a la pila
                            Node nuevoNodo = new Node(valor);
                            miPila.Push(nuevoNodo);

                            Console.WriteLine($">> Se agregó el valor [{valor}] a la pila.");
                            break;

                        case "2": // Pop
                            Node nodoSacado = miPila.Pop();
                            Console.WriteLine($"\n>> Se eliminó y recuperó el valor: [{nodoSacado.Value}]");
                            break;

                        case "3": // Peek
                            Node nodoCima = miPila.Peek();
                            Console.WriteLine($"\n>> El valor en la cima es: [{nodoCima.Value}]");
                            break;

                        case "4": // Count
                            Console.WriteLine($"\n>> Total de elementos en la pila: {miPila.Count()}");
                            break;

                        case "5": // IsEmpty
                            bool vacia = miPila.IsEmpty();
                            Console.WriteLine($"\n>> ¿La pila está vacía?: {(vacia ? "SÍ" : "NO")}");
                            break;

                        case "6": // Clear
                            miPila.Clear();
                            Console.WriteLine("\n>> La pila ha sido vaciada.");
                            break;

                        case "7": // ToString
                            Console.WriteLine("\nEstado actual de la pila:");
                            Console.WriteLine(miPila.ToString());
                            break;

                        case "8": // Salir
                            salir = true;
                            Console.WriteLine("\nSaliendo del programa...");
                            break;

                        default:
                            Console.WriteLine("\nOpción no reconocida.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nERROR: Por favor ingrese solo números válidos.");
                }
                catch (InvalidOperationException ex) // Captura errores de Pila vacía/llena
                {
                    Console.WriteLine($"\nADVERTENCIA LÓGICA: {ex.Message}");
                }
                catch (Exception ex) // Captura cualquier otro error
                {
                    Console.WriteLine($"\nERROR INESPERADO: {ex.Message}");
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                }
            }
        }
    }
}