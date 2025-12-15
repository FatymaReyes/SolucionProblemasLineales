using System;
using System.Collections.Generic;
using System.Threading; // Necesario para simular tiempo de espera en la cola

namespace SolucionProblemasLineales
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== RESOLUCIÓN DE PROBLEMAS CON ESTRUCTURAS LINEALES ===");
                Console.WriteLine("1. Problema de Pila: Balanceo de Paréntesis");
                Console.WriteLine("2. Problema de Cola: Simulación de Call Center");
                Console.WriteLine("3. Problema de Lista: Inventario de Tienda");
                Console.WriteLine("4. Salir");
                Console.Write("\nSelecciona una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": ResolverConPila(); break;
                    case "2": ResolverConCola(); break;
                    case "3": ResolverConLista(); break;
                    case "4": return;
                    default: Console.WriteLine("Opción no válida."); break;
                }

                Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
                Console.ReadKey();
            }
        }

        // --- CASO 1: USO DE PILA (STACK) ---
        // Problema: Verificar si una ecuación matemática tiene los paréntesis bien cerrados.
        static void ResolverConPila()
        {
            Console.WriteLine("\n--- 1. VERIFICADOR DE SINTAXIS (PILA) ---");
            Console.Write("Ingresa una ecuación matemática (ej: (a+b)*(c/d)): ");
            string ecuacion = Console.ReadLine();

            Stack<char> pilaParentesis = new Stack<char>();
            bool balanceado = true;

            foreach (char caracter in ecuacion)
            {
                if (caracter == '(')
                {
                    pilaParentesis.Push(caracter); // Guardamos paréntesis de apertura
                }
                else if (caracter == ')')
                {
                    if (pilaParentesis.Count == 0)
                    {
                        balanceado = false; // Hay un cierre sin apertura
                        break;
                    }
                    pilaParentesis.Pop(); // "Matamos" la pareja encontrada
                }
            }

            // Si al final la pila no está vacía, sobraron aperturas
            if (pilaParentesis.Count > 0) balanceado = false;

            if (balanceado)
                Console.WriteLine("✅ RESULTADO: La ecuación está correctamente balanceada.");
            else
                Console.WriteLine("❌ RESULTADO: Error de sintaxis (paréntesis incorrectos).");
        }

        // --- CASO 2: USO DE COLA (QUEUE) ---
        // Problema: Atender llamadas en orden de llegada (FIFO).
        static void ResolverConCola()
        {
            Console.WriteLine("\n--- 2. CALL CENTER (COLA) ---");
            Queue<string> llamadas = new Queue<string>();

            // Simulamos la llegada de llamadas
            Console.WriteLine("📞 Entrando llamadas al sistema...");
            llamadas.Enqueue("Llamada #101: Soporte Técnico");
            llamadas.Enqueue("Llamada #102: Ventas");
            llamadas.Enqueue("Llamada #103: Reclamos");

            Console.WriteLine($"Total en espera: {llamadas.Count}");
            Console.WriteLine("Procesando cola de atención...\n");

            while (llamadas.Count > 0)
            {
                string llamadaActual = llamadas.Dequeue(); // Sacamos al primero
                Console.WriteLine($"Atendiendo: {llamadaActual}...");
                Thread.Sleep(1000); // Pausa de 1 segundo para realismo
                Console.WriteLine("   -> Terminada.");
            }
            Console.WriteLine("\nTodas las llamadas han sido atendidas.");
        }

        // --- CASO 3: USO DE LISTA (LIST) ---
        // Problema: Administrar un inventario donde productos entran y salen de cualquier posición.
        static void ResolverConLista()
        {
            Console.WriteLine("\n--- 3. GESTIÓN DE INVENTARIO (LISTA) ---");
            List<string> inventario = new List<string> { "Laptop", "Mouse", "Teclado" };

            Console.WriteLine("Inventario inicial: " + string.Join(", ", inventario));

            // Agregar un producto nuevo
            Console.Write("\nIngresa producto a agregar: ");
            string nuevo = Console.ReadLine();
            inventario.Add(nuevo);

            // Eliminar un producto obsoleto
            Console.Write("Ingresa producto a eliminar (por venta): ");
            string vendido = Console.ReadLine();

            if (inventario.Contains(vendido))
            {
                inventario.Remove(vendido); // La lista ajusta el tamaño sola
                Console.WriteLine("Producto eliminado correctamente.");
            }
            else
            {
                Console.WriteLine("El producto no existe.");
            }

            Console.WriteLine("\nInventario Final:");
            for (int i = 0; i < inventario.Count; i++)
            {
                Console.WriteLine($"Item {i + 1}: {inventario[i]}");
            }
        }
    }
}