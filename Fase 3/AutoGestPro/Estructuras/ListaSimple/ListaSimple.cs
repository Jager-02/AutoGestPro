using System;

namespace AutoGestPro.Estructuras.ListaSimple

{
    // Definimos la clase ListaSimple, que es genérica, es decir, puede almacenar cualquier tipo de dato
    public class ListaSimple<T>
    {
        // Propiedad privada que mantiene el primer nodo de la lista
        private Nodo<T>? cabeza;

        // Constructor de la lista simple
        public ListaSimple()
        {
            // Inicializamos la lista vacía (cabeza es null al principio)
            cabeza = null;
        }

        // Método para insertar un nuevo nodo al final de la lista
        public void Insertar(T data)
        {
            // Creamos un nuevo nodo con el dato proporcionado
            Nodo<T> nuevo = new Nodo<T>(data);

            // Si la lista está vacía (cabeza es null), el nuevo nodo será el primero
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                // Si la lista no está vacía, recorremos la lista hasta llegar al último nodo
                Nodo<T> temp = cabeza;
                while (temp.Sig != null)
                {
                    temp = temp.Sig;  // Nos movemos al siguiente nodo
                }
                // Una vez en el último nodo, enlazamos el nuevo nodo
                temp.Sig = nuevo;
            }
        }

        // Método para eliminar un nodo con un dato específico de la lista
        public void Eliminar(T data)
        {
            // Si la lista está vacía, no hay nada que eliminar
            if (cabeza == null) return;

            // Si el nodo a eliminar es la cabeza de la lista, movemos la cabeza al siguiente nodo
            if (cabeza.Data!.Equals(data))
            {
                cabeza = cabeza.Sig;
                return;
            }

            // Si el nodo a eliminar no es la cabeza, buscamos el nodo con el dato
            Nodo<T> actual = cabeza;
            while (actual.Sig != null && !actual.Sig.Data!.Equals(data))
            {
                actual = actual.Sig;  // Avanzamos al siguiente nodo
            }

            // Si encontramos el nodo a eliminar, lo saltamos
            if (actual.Sig != null)
            {
                actual.Sig = actual.Sig.Sig;  // Saltamos el nodo a eliminar
            }
        }

        // Método para imprimir todos los elementos de la lista
        public void Imprimir()
        {
            // Comenzamos desde la cabeza de la lista
            Nodo<T>? temp = cabeza;
            while (temp != null)
            {
                // Imprimimos el dato del nodo actual
                Console.WriteLine(temp.Data);
                temp = temp.Sig;  // Avanzamos al siguiente nodo
            }
        }

        public void Recorrer(System.Action<T> accion)
        {
            Nodo<T>? actual = cabeza;
            while (actual != null)
            {
                accion(actual.Data);
                actual = actual.Sig;
            }
        }

        // Método para buscar un elemento usando un predicado
        public T? Buscar(Predicate<T> predicate)
        {
            Nodo<T>? temp = cabeza;
            while (temp != null)
            {
                if (predicate(temp.Data))
                    return temp.Data;
                temp = temp.Sig;
            }
            return default;
        }

        public List<T> ObtenerTodos()
        {
            List<T> lista = new List<T>();
            Nodo<T>? temp = cabeza;
            while (temp != null)
            {
                lista.Add(temp.Data);
                temp = temp.Sig;
            }
            return lista;
        }

        public Nodo<T>? ObtenerCabeza()
        {
            return cabeza;
        }
    }
}
