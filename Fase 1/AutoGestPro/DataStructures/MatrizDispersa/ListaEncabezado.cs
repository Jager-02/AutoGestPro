using System;
using System.Runtime.InteropServices;

namespace AutoGestPro.DataStructures.MatrizDispersa
{
    /// <summary>
    /// Lista doblemente enlazada de encabezados (para filas o columnas).
    /// Usa NodeEncabezado* en modo unsafe.
    /// </summary>
    public unsafe class ListaEncabezado
    {
        public NodeEncabezado* primero;
        public NodeEncabezado* ultimo;
        public int size;

        private string tipo;  // "Fila" o "Columna"

        public ListaEncabezado(string tipo)
        {
            this.tipo = tipo;
            primero = null;
            ultimo = null;
            size = 0;
        }

        /// <summary>
        /// Inserta un nuevo encabezado con ID 'id' en orden ascendente.
        /// </summary>
        public void insertar_nodoEncabezado(int id)
        {
            NodeEncabezado* nuevo = (NodeEncabezado*)Marshal.AllocHGlobal(sizeof(NodeEncabezado));
            nuevo->id = id;
            nuevo->siguiente = null;
            nuevo->anterior = null;
            nuevo->acceso = null;
            size++;

            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;
            }
            else
            {
                // Insertar ordenadamente
                if (id < primero->id)
                {
                    nuevo->siguiente = primero;
                    primero->anterior = nuevo;
                    primero = nuevo;
                }
                else if (id > ultimo->id)
                {
                    ultimo->siguiente = nuevo;
                    nuevo->anterior = ultimo;
                    ultimo = nuevo;
                }
                else
                {
                    NodeEncabezado* tmp = primero;
                    while (tmp != null)
                    {
                        if (id < tmp->id)
                        {
                            nuevo->siguiente = tmp;
                            nuevo->anterior = tmp->anterior;
                            tmp->anterior->siguiente = nuevo;
                            tmp->anterior = nuevo;
                            break;
                        }
                        tmp = tmp->siguiente;
                    }
                }
            }
        }

        /// <summary>
        /// Retorna el encabezado con ID 'id', o null si no existe.
        /// </summary>
        public NodeEncabezado* getEncabezado(int id)
        {
            NodeEncabezado* tmp = primero;
            while (tmp != null)
            {
                if (tmp->id == id)
                    return tmp;
                tmp = tmp->siguiente;
            }
            return null;
        }

        /// <summary>
        /// Muestra los encabezados en consola.
        /// </summary>
        public void Mostrar()
        {
            if (primero == null)
            {
                Console.WriteLine("Lista vacía.");
                return;
            }
            NodeEncabezado* tmp = primero;
            while (tmp != null)
            {
                Console.WriteLine($"{tipo} ID: {tmp->id}");
                tmp = tmp->siguiente;
            }
        }

        /// <summary>
        /// Destructor: libera la memoria de todos los nodos de encabezado.
        /// </summary>
        ~ListaEncabezado()
        {
            if (primero == null) return;
            while (primero != null)
            {
                NodeEncabezado* tmp = primero;
                primero = primero->siguiente;
                Marshal.FreeHGlobal((IntPtr)tmp);
            }
        }
    }
}
