using System;

namespace proyecto4_calculadora
{
    // Estructura de datos Pila (LIFO) para almacenar operadores y paréntesis temporalmente
    public class pila
    {
        // CORRECCIÓN 1: Se renombró la variable a 'cima' porque el método también se llamaba 'tope'
        private nodo cima;

        private class nodo
        {
            public char dato;
            public nodo siguiente;

            public nodo(char dato)
            {
                // CORRECCIÓN 2: Faltaba 'this.' para asignar el carácter al nodo
                this.dato = dato;
            }
        }

        // Verifica si no hay elementos en la pila
        public bool vacia()
        {
            return cima == null;
        }

        // Mete un carácter (operador o paréntesis) arriba de la pila
        public void apilar(char dato)
        {
            nodo nuevo = new nodo(dato);
            nuevo.siguiente = cima;
            cima = nuevo;
        }

        // Saca y devuelve el carácter de arriba de la pila
        public char desapilar()
        {
            if (vacia())
                return '\0'; // Carácter nulo si está vacía

            char dato = cima.dato;
            cima = cima.siguiente;

            return dato;
        }

        // Consulta qué carácter está arriba sin sacarlo de la pila
        public char tope()
        {
            if (vacia())
                return '\0';

            return cima.dato;
        }
    }

    internal class Program
    {
        // Define la jerarquía de operadores: mayor número = se resuelve primero
        static int prioridad(char operador)
        {
            if (operador == '+' || operador == '-')
                return 1;

            if (operador == '*' || operador == '/')
                return 2;

            if (operador == '^')
                return 3;

            return 0;
        }

        // Algoritmo Shunting-yard: transforma de infija (a+b) a posfija (ab+)
        static string infijaAposFija(string expresion)
        {
            pila pila = new pila();
            string salida = "";

            // Recorre cada carácter de la expresión escrita por el usuario
            foreach (char caracter in expresion)
            {
                if (caracter == ' ') continue; // Ignora espacios en blanco

                // 1. Si es número o letra (operando), pasa directo al resultado
                if (char.IsLetterOrDigit(caracter))
                {
                    salida += caracter;
                }
                // 2. Si es paréntesis que abre, se guarda en la pila
                else if (caracter == '(')
                {
                    pila.apilar(caracter);
                }
                // 3. Si es paréntesis que cierra, saca operadores hasta encontrar '('
                else if (caracter == ')')
                {
                    while (!pila.vacia() && pila.tope() != '(')
                    {
                        salida += pila.desapilar();
                    }
                    pila.desapilar(); // Elimina el '(' de la pila sin agregarlo a la salida
                }
                // 4. Si es un operador (+, -, *, /, ^)
                else if ("+-*/^".Contains(caracter))
                {
                    // CORRECCIÓN 3: Saca de la pila operadores con mayor o igual prioridad antes de apilar el nuevo
                    while (!pila.vacia() && prioridad(pila.tope()) >= prioridad(caracter))
                    {
                        salida += pila.desapilar();
                    }
                    pila.apilar(caracter);
                }
            }

            // 5. Al terminar de leer todo, vacía los operadores que quedaron en la pila
            while (!pila.vacia())
            {
                salida += pila.desapilar();
            }

            return salida;
        }

        static void Main()
        {
            Console.WriteLine("=== CALCULADORA (INFIJA A POSFIJA) ===");

            Console.Write("Expresion (ej. 3+4*2): ");
            string expresion = Console.ReadLine();

            string posfija = infijaAposFija(expresion);

            Console.WriteLine($"Posfija: {posfija}");
            Console.ReadKey();
        }
    }
}









