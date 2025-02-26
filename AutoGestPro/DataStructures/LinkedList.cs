using AutoGestPro.Models;

namespace AutoGestPro.DataStructures
{
    public class LinkedList
    {
        public class Node
        {
            public Usuario Data;
            public Node Next;

            public Node(Usuario data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node head;

        public LinkedList()
        {
            head = null;
        }

        public void Add(Usuario usuario)
        {
            Node newNode = new Node(usuario);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                    current = current.Next;
                current.Next = newNode;
            }
        }

        // Se pueden agregar métodos adicionales (Eliminar, Buscar, etc.)
    }
}
