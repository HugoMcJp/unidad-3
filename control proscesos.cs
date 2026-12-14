using System;
using System.Text;

namespace Proyecto9_Procesos
{
    // Estados posibles por los que pasa un proceso durante su ciclo de vida
    enum EstadoProceso { NUEVO, LISTO, EJECUTANDO, BLOQUEADO, TERMINADO }

    // Representa un proceso (PCB: Bloque de Control de Procesos)
    class Proceso
    {
        public int PID { get; }                   // Identificador único del proceso
        public string Nombre { get; }             // Nombre del programa/tarea
        public int Prioridad { get; }             // Nivel de prioridad asignado
        public EstadoProceso Estado { get; set; } // Estado actual del proceso
        public int TiempoEjecucion { get; }       // Tiempo total de CPU que necesita
        public int TiempoRestante { get; set; }   // Tiempo que aún le falta para terminar

        public Proceso(int pid, string nombre, int prioridad, int tiempo)
        {
            PID = pid;
            Nombre = nombre;
            Prioridad = prioridad;
            TiempoEjecucion = tiempo;
            TiempoRestante = tiempo;
            Estado = EstadoProceso.NUEVO; // Todo proceso nace en estado NUEVO
        }

        // Formatea el ID con dos dígitos (ej. P01, P02)
        public string Codigo => $"P{PID:D2}";

        public override string ToString() =>
            $"{Codigo} | {Nombre,-12} | Prioridad: {Prioridad} | {Estado,-10} | Tiempo: {TiempoEjecucion} (restante {TiempoRestante})";
    }

    // Nodo básico usado por la ListaEnlazada y la Cola dinámica
    class Nodo
    {
        public Proceso Dato;
        public Nodo Siguiente;
        public Nodo(Proceso p) { Dato = p; }
    }

    // 1. LISTA ENLAZADA: almacena el registro maestro de TODOS los procesos creados
    class ListaEnlazada
    {
        private Nodo cabeza; // Primer nodo de la lista

        // Agrega un proceso al final de la lista general
        public void Agregar(Proceso p)
        {
            var nuevo = new Nodo(p);
            if (cabeza == null) { cabeza = nuevo; return; }
            var actual = cabeza;
            while (actual.Siguiente != null) actual = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        // Busca un proceso por su PID recorriendo toda la lista
        public Proceso Buscar(int pid)
        {
            for (var a = cabeza; a != null; a = a.Siguiente)
                if (a.Dato.PID == pid) return a.Dato;
            return null;
        }

        // Desenlaza y elimina un proceso de la lista según su PID
        public bool Eliminar(int pid)
        {
            Nodo anterior = null, actual = cabeza;
            while (actual != null)
            {
                if (actual.Dato.PID == pid)
                {
                    if (anterior == null) cabeza = actual.Siguiente; // Era el primero
                    else anterior.Siguiente = actual.Siguiente;      // Salta el nodo eliminado
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
            return false;
        }

        // Imprime todos los procesos registrados sin importar su estado
        public void Mostrar()
        {
            if (cabeza == null) { Console.WriteLine("No hay procesos registrados."); return; }
            for (var a = cabeza; a != null; a = a.Siguiente)
                Console.WriteLine(a.Dato);
        }
    }

    // 2. COLA DINÁMICA (FIFO): almacena los procesos en estado BLOQUEADO
    class Cola
    {
        private Nodo frente, final; // Apuntadores al inicio y fin de la cola

        // Inserta un proceso bloqueado al final de la cola
        public void Encolar(Proceso p)
        {
            var nuevo = new Nodo(p);
            if (final == null) { frente = final = nuevo; }
            else { final.Siguiente = nuevo; final = nuevo; }
        }

        // Saca el primer proceso que entró a la cola
        public Proceso Desencolar()
        {
            if (frente == null) return null;
            var p = frente.Dato;
            frente = frente.Siguiente;
            if (frente == null) final = null; // Si quedó vacía, limpia 'final'
            return p;
        }

        // Elimina un proceso específico de cualquier posición de la cola
        public bool Eliminar(int pid)
        {
            Nodo anterior = null, actual = frente;
            while (actual != null)
            {
                if (actual.Dato.PID == pid)
                {
                    if (anterior == null) frente = actual.Siguiente;
                    else anterior.Siguiente = actual.Siguiente;
                    if (actual == final) final = anterior; // Actualiza 'final' si se borró el último
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
            return false;
        }

        // Devuelve los códigos de los procesos en fila (ej. P01 -> P03)
        public string Texto()
        {
            if (frente == null) return "(vacía)";
            string s = "";
            for (var a = frente; a != null; a = a.Siguiente)
                s += a.Dato.Codigo + (a.Siguiente != null ? " → " : "");
            return s;
        }
    }

    // 3. COLA CIRCULAR (Arreglo fijo): gestiona procesos LISTOS para planificación Round Robin
    class ColaCircular
    {
        private readonly Proceso[] datos; // Arreglo de capacidad limitada
        private int frente, cantidad;     // Índice del primero y contador de elementos

        public ColaCircular(int capacidad) { datos = new Proceso[capacidad]; }

        public bool EstaVacia => cantidad == 0;
        public bool EstaLlena => cantidad == datos.Length;

        // Inserta al final usando módulo (%) para dar la vuelta al arreglo si hay espacio libre al inicio
        public bool Encolar(Proceso p)
        {
            if (EstaLlena) return false;
            datos[(frente + cantidad) % datos.Length] = p;
            cantidad++;
            return true;
        }

        // Extrae el proceso del frente y avanza el índice circularmente
        public Proceso Desencolar()
        {
            if (EstaVacia) return null;
            var p = datos[frente];
            datos[frente] = null;
            frente = (frente + 1) % datos.Length;
            cantidad--;
            return p;
        }

        // Rota toda la cola para sacar únicamente el proceso que coincide con el PID
        public bool Eliminar(int pid)
        {
            bool hallado = false;
            int n = cantidad;
            for (int i = 0; i < n; i++)
            {
                var p = Desencolar();
                if (p.PID == pid) hallado = true; // No se vuelve a encolar
                else Encolar(p);                  // Los demás regresan en su mismo orden
            }
            return hallado;
        }

        // Muestra el orden de turnos actual en la cola circular
        public string Texto()
        {
            if (EstaVacia) return "(vacía)";
            string s = "";
            for (int i = 0; i < cantidad; i++)
                s += datos[(frente + i) % datos.Length].Codigo + (i < cantidad -
