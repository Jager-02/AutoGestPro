using AutoGestPro.Models;

namespace AutoGestPro.DataStructures.Cola
{
    public class ColaServicio
    {
        private NodoServicio? frente;
        private NodoServicio? final;

        public ColaServicio()
        {
            frente = null;
            final = null;
        }

        public void Encolar(Servicio servicio)
        {
            NodoServicio nuevoNodo = new NodoServicio(servicio);
            if (final == null)
            {
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                final.Sig = nuevoNodo;
                final = nuevoNodo;
            }
        }

        public Servicio? Desencolar()
        {
            if (frente == null)
                return null;

            Servicio data = frente.Data;
            frente = frente.Sig;
            if (frente == null)
                final = null;
            return data;
        }

        public void Print()
        {
            NodoServicio? temp = frente;
            while (temp != null)
            {
                Console.Write(temp.Data.ToString() + " <- ");
                temp = temp.Sig;
            }
            Console.WriteLine("NULL");
        }
    }
}
