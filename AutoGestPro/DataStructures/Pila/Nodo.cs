using AutoGestPro.Models;

namespace AutoGestPro.DataStructures.Pila
{
    public class NodoFactura
    {
        public Factura Data { get; set; }
        public NodoFactura? Sig { get; set; }

        public NodoFactura(Factura data)
        {
            Data = data;
            Sig = null;
        }
    }
}
