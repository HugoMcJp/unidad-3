using System;

namespace proyecto5_navegador
{
    // Estructura de datos Pila (LIFO: el último en entrar es el primero en salir)
    public class pila
    {
        // Apunta a la página que está en la cima de la pila
        private nodo tope;

        // Cada nodo representa una página guardada en el historial
        private class nodo
        {
            public string pagina;
            public nodo siguiente; // Apunta a la página que quedó debajo

            public nodo(string pagina)
            {
                // CORRECCIÓN 1: Faltaba 'this.' para guardar el nombre de la página
                this.pagina = pagina;
            }
        }

        // Apila una nueva página en la cima
        public void push(string pagina)
        {
            nodo Nodo = new nodo(pagina);
            Nodo.siguiente = tope; // El nuevo nodo apunta al que antes era el tope
            tope = Nodo;           // El nuevo nodo pasa a ser el tope actual
        }

        // Saca y devuelve la página que está en la cima de la pila
        public string pop()
        {
            if (tope == null)
                return null; // Si la pila está vacía, no devuelve nada

            string pagina = tope.pagina;
            tope = tope.siguiente; // Baja el tope al siguiente elemento

            return pagina;
        }
    }

    internal class Program
    {
        // Se usan dos pilas para simular los botones del navegador:
        static pila atras = new pila();    // Guarda las páginas ya visitadas
        static pila adelante = new pila(); // Guarda las páginas de las que regresaste

        static string actual = "inicio";

        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=== NAVEGADOR ===");
                Console.WriteLine($"Pagina actual: {actual}");
                Console.WriteLine("1. visitar pagina");
                Console.WriteLine("2. atras");
                Console.WriteLine("3. adelante");
                Console.WriteLine("0. salir");
                Console.Write("opcion: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        // Guarda la página actual en el historial 'atras' antes de ir a la nueva
                        atras.push(actual);

                        // CORRECCIÓN 2: Al visitar una página nueva, se limpia el historial 'adelante'
                        // (igual que en Chrome/Edge cuando entras a un enlace nuevo tras dar "Atrás")
                        adelante = new pila();

                        Console.Write("nueva pagina: ");
                        actual = Console.ReadLine();
                        break;

                    case 2:
                        // Saca la última página visitada de la pila 'atras'
                        string anterior = atras.pop();

                        if (anterior != null)
                        {
                            // Guarda la actual en 'adelante' por si quieres volver a avanzar
                            adelante.push(actual);
                            actual = anterior;
                        }
                        break;

                    case 3:
                        // Saca la página más reciente de la pila 'adelante'
                        string siguiente = adelante.pop();

                        if (siguiente != null)
                        {
                            // Regresa la actual a 'atras' y avanza a la siguiente
                            atras.push(actual);
                            actual = siguiente;
                        }
                        break;
                }

            } while (opcion != 0);
        }
    }
}
