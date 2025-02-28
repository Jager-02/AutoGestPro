using AutoGestPro.Models;
using AutoGestPro.DataStructures.Pila;

namespace AutoGestPro.Business
{
    public class FacturaManager
    {
        private PilaFactura facturasStack;

        public FacturaManager()
        {
            facturasStack = new PilaFactura();
        }

        // Agrega una factura a la pila
        public void AgregarFactura(Factura factura)
        {
            facturasStack.Push(factura);
            Console.WriteLine("Factura agregada a la pila.");
        }

        // Cancela (pop) la última factura
        public Factura? CancelarFactura()
        {
            Factura? factura = facturasStack.Pop();
            if (factura != null)
                Console.WriteLine("Factura cancelada: " + factura.ToString());
            else
                Console.WriteLine("No hay facturas para cancelar.");
            return factura;
        }

        public void MostrarFacturas()
        {
            Console.WriteLine("Facturas en la pila:");
            facturasStack.Print();
        }
    }
}
