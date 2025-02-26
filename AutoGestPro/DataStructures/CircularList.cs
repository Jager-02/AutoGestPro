using AutoGestPro.Models;

namespace AutoGestPro.DataStructures
{
    public class CircularList
    {
        public class Node
        {
            public Repuesto Data;
            public Node Next;

            public Node(Repuesto data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node tail;

        public CircularList()
        {
            tail = null;
        }

        public void Add(Repuesto repuesto)
        {
            Node newNode = new Node(repuesto);
            if (tail == null)
            {
                tail = newNode;
                tail.Next = tail;
            }
            else
            {
                newNode.Next = tail.Next;
                tail.Next = newNode;
                tail = newNode;
            }
        }

        // Se pueden agregar métodos adicionales (Eliminar, Buscar, etc.)
    }
}
