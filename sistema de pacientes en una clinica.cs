using System;

namespace proyecto1_clinica
{
    // Representa a cada paciente que llega a la clínica
    public class paciente
    {
        public int expediente { get; set; }
        public string nombre { get; set; }
        public int edad { get; set; }
        public int prioridad { get; set; }

        // Constructor: inicializa los datos del paciente usando 'this.'
        public paciente(int expediente, string nombre, int edad, int prioridad)
        {
            this.expediente = expediente;
            this.nombre = nombre;
            this.edad = edad;
            this.prioridad = prioridad;
        }

        // Da formato al texto cuando se imprime un paciente en consola
        public override string ToString()
        {
            return $"Expediente: {expediente} | Nombre: {nombre} | Edad: {edad} | Prioridad: {prioridad}";
        }
    }

    // Eslabón de la cola enlazada: guarda al paciente y apunta al que sigue en la fila
    public class nodo
    {
        public paciente datos;
        public nodo siguiente;

        public nodo(paciente paciente)
        {
            datos = paciente;
            siguiente = null;
        }
    }

    // Estructura de datos Cola (FIFO: el primero en llegar es el primero en ser atendido)
    public class Cola
    {
        private nodo frente; // Apunta al primer paciente en la fila
        private nodo final;  // Apunta al último paciente que llegó

        public Cola()
        {
            frente = null;
            final = null;
        }

        // Forma un paciente nuevo al final de la cola
        public void encolar(paciente paciente)
        {
            nodo nuevoNodo = new nodo(paciente);
            if (frente == null)
            {
                // Si la cola está vacía, el nuevo es tanto el frente como el final
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                // Si ya hay gente, el último apunta al nuevo y actualizamos el final
                final.siguiente = nuevoNodo;
                final = nuevoNodo;
            }
        }

        // Saca y devuelve al paciente que está hasta adelante para atenderlo
        public paciente desencolar()
        {
            if (frente == null)
                return null; // No hay pacientes esperando

            paciente paciente = frente.datos;
            frente = frente.siguiente; // El segundo de la fila pasa a ser el primero

            // Si la fila quedó vacía, limpiamos también el apuntador 'final'
            if (frente == null)
                final = null;

            return paciente;
        }

        // Recorre toda la cola desde el frente hasta el final e imprime cada paciente
        public void mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay pacientes registrados.");
                return;
            }

            nodo aux = frente;
            while (aux != null)
            {
                Console.WriteLine(aux.datos);
                aux = aux.siguiente;
            }
        }
    }

    internal class Program
    {
        // Instancia global de la cola de pacientes
        static Cola pacientes = new Cola();

        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("===== CLINICA =====");
                Console.WriteLine("1. Registrar paciente");
                Console.WriteLine("2. Atender paciente");
                Console.WriteLine("3. Mostrar pacientes");
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        registrarPaciente(); // Nombre unificado con el método de abajo
                        break;
                    case 2:
                        atenderPaciente();   // Nombre unificado con el método de abajo
                        break;
                    case 3:
                        pacientes.mostrar();
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

        // Pide los datos por consola y agrega el paciente a la cola
        static void registrarPaciente()
        {
            Console.Write("Expediente: ");
            int expediente = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());

            Console.Write("Prioridad: ");
            int prioridad = int.Parse(Console.ReadLine());

            paciente paciente = new paciente(expediente, nombre, edad, prioridad);
            pacientes.encolar(paciente);

            Console.WriteLine("Paciente registrado.");
            Console.ReadKey();
        }

        // Saca al primer paciente de la cola y muestra sus datos en pantalla
        static void atenderPaciente()
        {
            paciente paciente = pacientes.desencolar();

            // CORRECCIÓN: Debe comprobar '== null' para saber si estaba vacía
            if (paciente == null)
            {
                Console.WriteLine("No hay pacientes.");
            }
            else
            {
                Console.WriteLine("Atendiendo:");
                Console.WriteLine(paciente);
            }

            Console.ReadKey();
        }
    }
}









                    




