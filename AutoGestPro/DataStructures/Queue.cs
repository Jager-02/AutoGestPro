using AutoGestPro.Models;

namespace AutoGestPro.DataStructures
{
    public class Queue
    {
        public class Node
        {
            public Servicio Data;
            public Node Next;

            public Node(Servicio data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node front;
        private Node rear;

        public Queue()
        {
            front = rear = null;
        }

        public void Enqueue(Servicio servicio)
        {
            Node newNode = new Node(servicio);
            if (rear == null)
            {
                front = rear = newNode;
                return;
            }
            rear.Next = newNode;
            rear = newNode;
        }

        public Servicio Dequeue()
        {
            if (front == null)
                return null;
            Servicio servicio = front.Data;
            front = front.Next;
            if (front == null)
                rear = null;
            return servicio;
        }

        // Métodos adicionales pueden incluir la visualización o consulta de la cola.
    }
}
