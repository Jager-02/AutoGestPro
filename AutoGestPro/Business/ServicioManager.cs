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

        // Agrega un servicio a la cola
        public void AgregarServicio(Servicio servicio)
        {
            serviciosQueue.Encolar(servicio);
            Console.WriteLine("Servicio encolado.");
        }

        // Atiende (desencola) un servicio
        public Servicio? AtenderServicio()
        {
            Servicio? servicio = serviciosQueue.Desencolar();
            if (servicio != null)
                Console.WriteLine("Servicio atendido: " + servicio.ToString());
            else
                Console.WriteLine("No hay servicios en cola.");
            return servicio;
        }

        public void MostrarServicios()
        {
            Console.WriteLine("Servicios en cola:");
            serviciosQueue.Print();
        }

        // === Nuevo método: retorna todos los servicios (cola completa) como una lista. ===
        public List<Servicio> GetAllServices()
        {
            return serviciosQueue.GetAllServices();
        }
    }
}
