using AutoGestPro.Models;
using AutoGestPro.DataStructures.Cola;
using System.Collections.Generic;

namespace AutoGestPro.Business
{
    public class ServicioManager
    {
        private ColaServicio serviciosQueue;

        public ServicioManager()
        {
            serviciosQueue = new ColaServicio();
        }

        public void AgregarServicio(Servicio servicio)
        {
            serviciosQueue.Encolar(servicio);
            System.Console.WriteLine("Servicio encolado.");
        }

        public Servicio? AtenderServicio()
        {
            Servicio? servicio = serviciosQueue.Desencolar();
            if (servicio != null)
                System.Console.WriteLine("Servicio atendido: " + servicio.ToString());
            else
                System.Console.WriteLine("No hay servicios en cola.");
            return servicio;
        }

        public void MostrarServicios()
        {
            System.Console.WriteLine("Servicios en cola:");
            serviciosQueue.Print();
        }

        // Método para obtener la lista completa de servicios
        public List<Servicio> GetAllServices()
        {
            return serviciosQueue.GetAllServices();
        }
    }
}
