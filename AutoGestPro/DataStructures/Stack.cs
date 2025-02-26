using AutoGestPro.Models;

namespace AutoGestPro.DataStructures
{
    public class Stack
    {
        private class Node
        {
            public Factura Data;
            public Node Next;

            public Node(Factura data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node top;

        public Stack()
        {
            top = null;
        }

        public void Push(Factura factura)
        {
            Node newNode = new Node(factura);
            newNode.Next = top;
            top = newNode;
        }

        public Factura Pop()
        {
            if (top == null)
                return null;
            Factura factura = top.Data;
            top = top.Next;
            return factura;
        }

        // Se pueden agregar métodos adicionales para visualizar la pila, etc.
    }
}
