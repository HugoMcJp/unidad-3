using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Proyecto10_Pedidos
{
    // =========================================================================
    // 1. ESTRUCTURAS DE DATOS GENÉRICAS (Implementadas desde cero con nodos)
    // =========================================================================

    // Nodo genérico: sirve como eslabón base para la ListaEnlazada, Cola y Pila
    public class Nodo<T>
    {
        public T Dato;
        public Nodo<T> Siguiente;
        public Nodo(T dato) { Dato = dato; }
    }

    // LISTA ENLAZADA GENÉRICA: almacena colecciones dinámicas (catálogo, ítems de pedido, registro global)
    // Implementa IEnumerable<T> para poder recorrerse con ciclos 'foreach'
    public class ListaEnlazada<T> : IEnumerable<T> where T : class
    {
        private Nodo<T> cabeza; // Primer elemento de la lista
        private Nodo<T> ultimo; // Apuntador al final para insertar en O(1) sin recorrer todo
        public int Cantidad { get; private set; }

        public void AgregarAlFinal(T dato)
        {
            var nuevo = new Nodo<T>(dato);
            if (cabeza == null) { cabeza = nuevo; ultimo = nuevo; }
            else { ultimo.Siguiente = nuevo; ultimo = nuevo; }
            Cantidad++;
        }

        // Busca el primer elemento que cumpla una condición lambda (ej. p => p.Id == id)
        public T Buscar(Func<T, bool> condicion)
        {
            var actual = cabeza;
            while (actual != null)
            {
                if (condicion(actual.Dato)) return actual.Dato;
                actual = actual.Siguiente;
            }
            return null;
        }

        // Desenlaza y elimina el primer nodo que cumpla la condición
        public bool Eliminar(Func<T, bool> condicion)
        {
            Nodo<T> actual = cabeza, anterior = null;
            while (actual != null)
            {
                if (condicion(actual.Dato))
                {
                    if (anterior == null) cabeza = actual.Siguiente;
                    else anterior.Siguiente = actual.Siguiente;
                    if (actual == ultimo) ultimo = anterior;
                    Cantidad--;
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
            return false;
        }

        public IEnumerator<T> GetEnumerator()
        {
            var actual = cabeza;
            while (actual != null) { yield return actual.Dato; actual = actual.Siguiente; }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    // COLA SIMPLE (FIFO): gestiona los pedidos con prioridad Normal por orden de llegada
    public class Cola<T> : IEnumerable<T> where T : class
    {
        private Nodo<T> frente; // Siguiente pedido a despachar
        private Nodo<T> final;  // Último pedido que entró
        public int Cantidad { get; private set; }

        public void Encolar(T dato)
        {
            var nuevo = new Nodo<T>(dato);
            if (final == null) { frente = nuevo; final = nuevo; }
            else { final.Siguiente = nuevo; final = nuevo; }
            Cantidad++;
        }

        public T Desencolar()
        {
            if (frente == null) return null;
            var dato = frente.Dato;
            frente = frente.Siguiente;
            if (frente == null) final = null;
            Cantidad--;
            return dato;
        }

        public T Frente() => frente == null ? null : frente.Dato;

        // Permite sacar un pedido de en medio de la cola si el cliente lo cancela
        public bool Eliminar(Func<T, bool> condicion)
        {
            Nodo<T> actual = frente, anterior = null;
            while (actual != null)
            {
                if (condicion(actual.Dato))
                {
                    if (anterior == null) frente = actual.Siguiente;
                    else anterior.Siguiente = actual.Siguiente;
                    if (actual == final) final = anterior;
                    Cantidad--;
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
            return false;
        }

        public IEnumerator<T> GetEnumerator()
        {
            var actual = frente;
            while (actual != null) { yield return actual.Dato; actual = actual.Siguiente; }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    // COLA DE PRIORIDAD: ordena pedidos Urgentes (1) antes que los de prioridad Alta (2)
    public class ColaPrioridad<T> : IEnumerable<T> where T : class
    {
        private class NodoP
        {
            public T Dato;
            public int Prioridad;
            public NodoP Siguiente;
            public NodoP(T dato, int prioridad) { Dato = dato; Prioridad = prioridad; }
        }

        private NodoP cabeza;
        public int Cantidad { get; private set; }

        // Inserta cada pedido en la posición ordenada según su número de prioridad
        public void Encolar(T dato, int prioridad)
        {
            var nuevo = new NodoP(dato, prioridad);
            if (cabeza == null || prioridad < cabeza.Prioridad)
            {
                nuevo.Siguiente = cabeza;
                cabeza = nuevo;
            }
            else
            {
                var actual = cabeza;
                while (actual.Siguiente != null && actual.Siguiente.Prioridad <= prioridad)
                    actual = actual.Siguiente;
                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
            }
            Cantidad++;
        }

        public T Desencolar()
        {
            if (cabeza == null) return null;
            var dato = cabeza.Dato;
            cabeza = cabeza.Siguiente;
            Cantidad--;
            return dato;
        }

        // Permite cancelar un pedido urgente antes de que sea procesado
        public bool Eliminar(Func<T, bool> condicion)
        {
            NodoP actual = cabeza, anterior = null;
            while (actual != null)
            {
                if (condicion(actual.Dato))
                {
                    if (anterior == null) cabeza = actual.Siguiente;
                    else anterior.Siguiente = actual.Siguiente;
                    Cantidad--;
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
            return false;
        }

        public IEnumerator<T> GetEnumerator()
        {
            var actual = cabeza;
            while (actual != null) { yield return actual.Dato; actual = actual.Siguiente; }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    // PILA (LIFO): guarda el historial de movimientos (el más reciente aparece primero)
    public class Pila<T> : IEnumerable<T> where T : class
    {
        private Nodo<T> tope;
        public int Cantidad { get; private set; }

        public void Push(T dato)
        {
            var nuevo = new Nodo<T>(dato) { Siguiente = tope };
            tope = nuevo;
            Cantidad++;
        }

        public T Pop()
        {
            if (tope == null) return null;
            var dato = tope.Dato;
            tope = tope.Siguiente;
            Cantidad--;
            return dato;
        }

        public T Peek() => tope == null ? null : tope.Dato;

        public IEnumerator<T> GetEnumerator()
        {
            var actual = tope;
            while (actual != null) { yield return actual.Dato; actual = actual.Siguiente; }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    // =========================================================================
    // 2. MODELOS DE DOMINIO Y VALIDACIÓN DE ENTRADAS
    // =========================================================================

    public enum Prioridad { Urgente = 1, Alta = 2, Normal = 3 }
    public enum Estado { Pendiente, Procesado, Cancelado }

    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public decimal Precio { get; set; }
        public int Existencias { get; set; }
        public string Categoria { get; set; } = "";

        public override string ToString() =>
            $"[{Id}] {Nombre,-20} {Precio,10:C2}  Existencias: {Existencias,4}  Categoría: {Categoria}";
    }

    // Representa una línea dentro de un pedido (ej. 2 x Mouse inalámbrico)
    public class ItemPedido
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }

    public class Pedido
    {
        public int Numero { get; set; }
        public string Cliente { get; set; } = "";
        public DateTime Fecha { get; set; }
        public ListaEnlazada<ItemPedido> Productos { get; } = new ListaEnlazada<ItemPedido>(); // Carrito del pedido
        public Prioridad Prioridad { get; set; }
        public Estado Estado { get; set; } = Estado.Pendiente;

        // Suma automáticamente los subtotales de todos los productos del pedido
        public decimal Total
        {
            get
            {
                decimal total = 0;
                foreach (var item in Productos) total += item.Subtotal;
                return total;
            }
        }

        public void Mostrar()
        {
            Console.WriteLine($"Pedido #{Numero} | Cliente: {Cliente} | Fecha: {Fecha:dd/MM/yyyy HH:mm} | " +
                              $"Prioridad: {Prioridad} | Estado: {Estado}");
            foreach (var item in Productos)
                Console.WriteLine($"     - {item.Cantidad} x {item.Nombre} ({item.PrecioUnitario:C2}) = {item.Subtotal:C2}");
            Console.WriteLine($"     Total: {Total:C2}");
        }
    }

    // Helper estático para validar que los datos ingresados por consola
