namespace proyecto7_musica
{
    public class cancion
    {
        public string nombre { get; set; }
        public string artista { get; set; }

        public cancion(string nombre, string artista)
        {
            nombre = nombre;
            artista = artista;
        }

        public override string ToString()
        {
            return $"Nombre: {nombre}-{artista}";
        }
    }
}

namespace proyecto7_musica
{
    public class listacircular
    {
        private nodo actual;

        private class nodo
        {
            public cancion datos;
            public nodo siguiente;
            public nodo(cancion cancion)
            {
                datos = cancion;
            }
        }

        public void agregar(cancion cancion)
        {
            nodo nuevo = new nodo(cancion);
            if (actual == null)
            {
                actual = nuevo;
                nuevo.siguiente = nuevo;
                return;
            }

            nodo auxiliar = actual;

            while (auxiliar.siguiente != actual)
                auxiliar = auxiliar.siguiente;

            auxiliar.siguiente = nuevo;
            nuevo.siguiente = actual;
        }

        public void siguiente()
        {
            if (actual != null)
            {
                actual = actual.siguiente;
                console.writeline($"Reproduciendo: {actual.datos}");
            }
        }

        public void mostrar()
        {
            if (actual == null)
                return;

            nodo auxiliar = actual;

            do
            {
                console.writeline(auxiliar.datos);
                auxiliar = auxiliar.siguiente;

            } while (auxiliar != actual);
        }
    }
}

namespace proyecto7_musica
{
    internal class Program
    {
        static listacircular playlist = new listacircular();

        static void Main();

        console.writeline("===REPRODUCTOR===");
        console.writeline("1. Agregar canción");
        console.writeline("2. Siguiente ");
        console.writeline("3. Mostrar playlist");
        console.writeline("0 Salir");

        opcion = int.parse(console.readline());

        switch (opcion)
        {
            case 1:
                console.write("canción:");
                string nombre = console.readline();

        console.write("artista:");
                string artista = console.readline();

        playlist.agregar(new cancion(nombre, artista));
            break;

            case 2:
                playlist.siguiente();
                console.readkey();
                break;

            case 3:
                playlist.mostrar();
                console.readkey();
                break;
        }
     
}


    


 
     


     






             




                


