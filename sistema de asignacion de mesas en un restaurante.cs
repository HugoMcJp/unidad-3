using System;

namespace proyecto2_restaurante
{
    // Representa a cada grupo de clientes que llega al restaurante
    public class cliente
    {
        public string nombre { get; set; }
        public int Personas { get; set; }

        // Constructor: guarda el nombre y la cantidad de personas del grupo
        public cliente(string nombre, int cantidadPersonas)
        {
            // CORRECCIÓN 1: Se usa 'this.' y el parámetro 'cantidadPersonas' para que no queden vacíos
            this.nombre = nombre;
            this.Personas = cantidadPersonas;
        }

        // Da formato de texto al imprimir el cliente en consola
        public override string ToString()
        {
            return $"{nombre} - {Personas} personas";
        }
    }

    // CORRECCIÓN 2: Faltaba crear la clase Nodo que sostiene cada elemento de la cola
    public class Nodo
    {
        public cliente Cliente;
        public Nodo Siguiente; // Apunta al grupo que llegó después

        public Nodo(cliente cliente)
        {
            this.Cliente = cliente;
        }
    }

    // Estructura de datos Cola (FIFO: primero en entrar, primero en salir)
    public class cola
    {
        private Nodo frente; // Apunta al primer grupo en la fila (el siguiente en pasar)
        private Nodo final;  // Apunta al último grupo que llegó a la fila

        // Agrega un nuevo grupo de clientes al final de la fila
        public void encolar(cliente cliente)
        {
            Nodo nuevoNodo = new Nodo(cliente);
            if (frente == null)
            {
                // Si la fila estaba vacía, el nuevo es tanto el primero como el último
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                // Si ya había gente, el último apunta al nuevo y el nuevo pasa a ser el final
                final.Siguiente = nuevoNodo;
                final = nuevoNodo;
            }
        }

        // Saca y devuelve al grupo que está hasta adelante para darle mesa
        public cliente desencolar()
        {
            // CORRECCIÓN 3: Se cerró la llave del 'if' antes de continuar con el resto del método
            if (frente == null)
            {
                return null; // No hay nadie esperando
            }

            cliente cliente = frente.Cliente;
            frente = frente.Siguiente; // El segundo grupo pasa a ser el primero

            // Si la fila quedó vacía tras sacar al cliente, limpiamos también 'final'
            if (frente == null)
                final = null;

            return cliente;
        }

        // Recorre toda la fila desde el frente hasta el final e imprime cada grupo
        public void mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay clientes en espera.");
                return;
            }

            Nodo actual = frente;
            while (actual != null)
            {
                // CORRECCIÓN 4: Se usa 'actual.Cliente' (antes decía actual.datos)
                Console.WriteLine(actual.Cliente);
                actual = actual.Siguiente;
            }
        }
    }

    internal class program
    {
        // Instancia global de la cola de espera del restaurante
        static cola espera = new cola();

        // CORRECCIÓN 5: 'Main' y 'Console' llevan mayúscula inicial en C#
        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=== RESTAURANTE ===");
                Console.WriteLine("1. Agregar cliente");
                Console.WriteLine("2. Asignar mesa");
                Console.WriteLine("3. Mostrar espera");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        agregar();
                        break;

                    case 2:
                        // CORRECCIÓN 6: El nombre del método no puede llevar espacios
                        asignarmesa();
                        break;

                    case 3:
                        espera.mostrar();
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

        // Pide los datos por teclado y forma al cliente en la cola
        static void agregar()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Número de personas: "); // CORRECCIÓN 7: Faltaba ';' al final
            int personas = int.Parse(Console.ReadLine());

            espera.encolar(new cliente(nombre, personas));

            Console.WriteLine("Cliente agregado.");
            Console.ReadKey();
        }

        // Atiende al primer cliente de la cola y le asigna mesa
        static void asignarmesa()
        {
            cliente cliente = espera.desencolar();

            if (cliente == null)
                Console.WriteLine("No hay clientes.");
            else
                Console.WriteLine($"Mesa asignada a: {cliente}");

            Console.ReadKey();
        }
    }
}






