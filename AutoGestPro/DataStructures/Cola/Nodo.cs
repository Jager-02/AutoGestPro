using AutoGestPro.Models;

namespace AutoGestPro.DataStructures.Cola
{
    public class NodoServicio
    {
        public Servicio Data { get; set; }
        public NodoServicio? Sig { get; set; }

        public NodoServicio(Servicio data)
        {
            Data = data;
            Sig = null;
        }
    }
}
