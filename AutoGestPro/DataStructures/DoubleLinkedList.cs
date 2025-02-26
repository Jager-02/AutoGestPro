using AutoGestPro.Models;
using System;

namespace AutoGestPro.DataStructures
{
    public unsafe class DoubleLinkedList
    {
        public class Node
        {
            public Vehiculo Data;
            public Node* Next;
            public Node* Prev;

            public Node(Vehiculo data)
            {
                Data = data;
                Next = null;
                Prev = null;
            }
        }

        private Node* head;
        private Node* tail;

        public DoubleLinkedList()
        {
            head = null;
            tail = null;
        }

        // Método conceptual para agregar un vehículo
        public void Add(Vehiculo vehiculo)
        {
            // Nota: Este método es ilustrativo. La asignación de memoria en un contexto unsafe
            // debe realizarse con cuidado para evitar fugas de memoria.
            Node* newNode = (Node*)System.Runtime.InteropServices.Marshal.AllocHGlobal(sizeof(Node));
            // Inicializar manualmente los campos del nodo
            newNode->Data = vehiculo;
            newNode->Next = null;
            newNode->Prev = tail;

            if (head == null)
            {
                head = newNode;
                tail = newNode;
                newNode->Prev = null;
            }
            else
            {
                tail->Next = newNode;
                tail = newNode;
            }
        }

        // Métodos adicionales (Eliminar, Buscar, etc.) deben implementar la correcta gestión de memoria.
    }
}
