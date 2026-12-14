using System;

namespace proyecto7_musica
{
    // Representa cada canción de la lista de reproducción
    public class cancion
    {
        public string nombre { get; set; }
        public string artista { get; set; }

        // Constructor: guarda el nombre y el artista usando 'this.'
        public cancion(string nombre, string artista)
        {
            this.nombre = nombre;
            this.artista = artista;
        }

        // Da formato de texto al imprimir la canción en consola
        public override string ToString()
        {
            return $"Nombre: {nombre} - {artista}";
        }
    }

    // Estructura de datos Lista Circular: el último nodo apunta de regreso al primero (bucle infinito)
    public class listacircular
    {
        private nodo actual; // Apunta a la canción que está sonando en este momento

        // Cada nodo guarda una canción y la referencia hacia la siguiente canción
        private class nodo
        {
            public cancion datos;
            public nodo siguiente;

            public nodo(cancion cancion)
            {
                datos = cancion;
            }
        }

        // Agrega una canción nueva al final de la playlist cerrando el círculo
        public void agregar(cancion cancion)
        {
            nodo nuevo = new nodo(cancion);

            // Caso 1: Si la playlist está vacía, la canción se apunta a sí misma
            if (actual == null)
            {
                actual = nuevo;
                nuevo.siguiente = nuevo;
                return;
            }

            // Caso 2: Recorre la lista hasta encontrar la última canción (la que apunta a 'actual')
            nodo auxiliar = actual;
            while (auxiliar.siguiente != actual)
                auxiliar = auxiliar.siguiente;

            // Inserta la nueva canción al final y la enlaza de vuelta con 'actual'
            auxiliar.siguiente = nuevo;
            nuevo.siguiente = actual;
        }

        // Avanza el apuntador 'actual' a la siguiente canción y la muestra
        public void siguiente()
        {
            if (actual == null)
            {
                Console.WriteLine("La playlist está vacía.");
                return;
            }

            actual = actual.siguiente;
            Console.WriteLine($"Reproduciendo: {actual.datos}");
        }

        // Recorre toda la playlist una vuelta completa usando do-while
        public void mostrar()
        {
            if (actual == null)
            {
                Console.WriteLine("La playlist está vacía.");
                return;
            }

            nodo auxiliar = actual;

            // Se usa do-while porque al inicio 'auxiliar' ya es igual a 'actual'
            do
            {
                Console.WriteLine(auxiliar.datos);
                auxiliar = auxiliar.siguiente;
            } while (auxiliar != actual); // Se detiene cuando da la vuelta completa
        }
    }

    internal class Program
    {
        // Instancia global de la lista circular de canciones
        static listacircular playlist = new listacircular();

        // CORRECCIÓN: Se abrieron llaves en Main() y se agregó el ciclo do-while del menú
        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=== REPRODUCTOR ===");
                Console.WriteLine("1. Agregar canción");
                Console.WriteLine("2. Siguiente");
                Console.WriteLine("3. Mostrar playlist");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Canción: ");
                        string nombre = Console.ReadLine();

                        Console.Write("Artista: ");
                        string artista = Console.ReadLine();

                        playlist.agregar(new cancion(nombre, artista));
                        Console.WriteLine("Canción agregada.");
                        Console.ReadKey();
                        break;

                    case 2:
                        playlist.siguiente();
                        Console.ReadKey();
                        break;

                    case 3:
                        playlist.mostrar();
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }
    }
}



                


