using System;

namespace proyecto8_Banco
{
    public class cliente
    {
        // Propiedades que guardan la información de cada cliente
        public int turno { get; set; }
        public string nombre { get; set; }
        public int prioridad { get; set; }

        // Constructor: inicializa un cliente nuevo usando 'this' para no confundir variables
        public cliente(int turno, string nombre, int prioridad)
        {
            this.turno = turno;
            this.nombre = nombre;
            this.prioridad = prioridad;
        }

        // Define cómo se mostrará el cliente en texto al imprimirlo
        public override string ToString()
        {
            return $"Turno: {turno}, Nombre: {nombre}, Prioridad: {prioridad}";
        }
    }

    public class colaprioridad
    {
        // Apuntador al primer cliente de la fila (el de mayor urgencia)
        private nodo frente;

        // Clase interna: representa cada eslabón de la fila enlazada
        private class nodo
        {
            public cliente datos;
            public nodo siguiente; // Apunta al cliente que sigue detrás

            public nodo(cliente datos)
            {
                this.datos = datos;
            }
        }

        // Agrega un cliente ordenándolo según su prioridad (menor número = mayor urgencia)
        public void insertar(cliente cliente)
        {
            nodo nuevo = new nodo(cliente);

            // Caso 1: La fila está vacía o el nuevo cliente es más urgente que el primero
            if (frente == null || cliente.prioridad < frente.datos.prioridad)
            {
                nuevo.siguiente = frente;
                frente = nuevo;
                return;
            }

            // Caso 2: Avanza por la fila hasta encontrar su posición exacta
            nodo actual = frente;
            while (actual.siguiente != null && actual.siguiente.datos.prioridad <= cliente.prioridad)
            {
                actual = actual.siguiente;
            }

            // Enlaza el nuevo cliente en medio o al final de la fila
            nuevo.siguiente = actual.siguiente;
            actual.siguiente = nuevo;
        }

        // Saca y devuelve al cliente que está hasta adelante de la fila
        public cliente atender()
        {
            if (frente == null)
                return null; // Retorna null si no hay nadie esperando

            cliente cliente = frente.datos;
            frente = frente.siguiente; // El segundo de la fila pasa a ser el primero

            return cliente;
        }

        // Recorre toda la fila desde el frente hasta el final e imprime cada cliente
        public void mostrar()
        {
            nodo actual = frente;
            while (actual != null)
            {
                Console.WriteLine(actual.datos);
                actual = actual.siguiente;
            }
        }
    }

    // Bloque principal de prueba
    class Program
    {
        static void Main()
        {
            colaprioridad banco = new colaprioridad();

            // Llegan clientes en desorden de prioridad
            banco.insertar(new cliente(1, "Carlos", 3)); // Prioridad baja
            banco.insertar(new cliente(2, "Ana", 1));    // Prioridad alta (pasa hasta adelante)
            banco.insertar(new cliente(3, "Luis", 2));   // Prioridad media (queda en medio)

            Console.WriteLine("--- Fila ordenada por prioridad ---");
            banco.mostrar();

            Console.WriteLine("\n--- Atendiendo al primero ---");
            Console.WriteLine("Atendido: " + banco.atender());

            Console.WriteLine("\n--- Fila restante ---");
            banco.mostrar();
        }
    }
}
    








