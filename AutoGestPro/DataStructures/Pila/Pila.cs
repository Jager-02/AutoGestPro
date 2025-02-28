using AutoGestPro.Models;

namespace AutoGestPro.DataStructures.Pila
{
    public class PilaFactura
    {
        private NodoFactura? tope;

        public PilaFactura()
        {
            tope = null;
        }

        public void Push(Factura factura)
        {
            NodoFactura nuevoNodo = new NodoFactura(factura);
            nuevoNodo.Sig = tope;
            tope = nuevoNodo;
        }

        public Factura? Pop()
        {
            if (tope == null)
                return null;

            Factura data = tope.Data;
            tope = tope.Sig;
            return data;
        }

        public void Print()
        {
            NodoFactura? temp = tope;
            while (temp != null)
            {
                Console.Write(temp.Data.ToString() + " -> ");
                temp = temp.Sig;
            }
            Console.WriteLine("NULL");
        }
    }
}
