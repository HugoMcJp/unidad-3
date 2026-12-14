namespace proyecto8_Banco
{
    public class cliente
    {
        public int turno { get; set; }
        public string nombre { get; set; }
        public int prioridad { get; set; }

        public cliente(int turno, string nombre, int prioridad)
        {
            turno = turno;
            nombre = nombre;
            prioridad = prioridad;
        }

        public override string ToString()
        {
            return $"Turno: {turno}, Nombre: {nombre}, Prioridad: {prioridad}";
        }
    }
}

namespace proyecto8_Banco
{
    public class colaprioridad
    {
        private nodo frente;
        private class nodo
        {
            public cliente datos;
            public nodo siguiente;

            public nodo(cliente datos)
            {
                datos = datos;
            }
        }

        public void insertar(cliente cliente)
        {
            nodo nuevo = new nodo(cliente);

            if (frente == null || cliente.prioridad < frente.datos.prioridad)
            {
                nuevo.siguiente = frente;
                frente = nuevo;
                return;
            }

            nodo actual = frente;

            while (actual.siguiente != null && actual.siguiente.datos.prioridad <= cliente.prioridad)
            {
                actual = actual.siguiente;
            }

            nuevo.siguiente = actual.siguiente;
            actual.siguiente = nuevo;
        }

        public cliente atender()
        {
            if (frente == null)
                return null;

            cliente cliente = frente.datos;
            frente = frente.siguiente;

            return cliente;
        }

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
}



    








