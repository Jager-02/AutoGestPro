using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoGestPro.Entidades
{
    public class Servicio
    {
        public int Id { get; set; }

        // ✅ Ahora puede contener múltiples repuestos
        public List<Repuesto> Repuestos { get; set; } = new();

        public int IdVehiculo { get; set; }
        public string Detalles { get; set; }

        // ✅ Total calculado automáticamente
        public double Total => Repuestos.Sum(r => r.Costo);

        public Servicio(int id, List<Repuesto> repuestos, int idVehiculo, string detalles)
        {
            Id = id;
            Repuestos = repuestos;
            IdVehiculo = idVehiculo;
            Detalles = detalles;
        }

        public override string ToString()
        {
            return $"Servicio {Id} - Vehículo: {IdVehiculo} - Total: Q{Total:0.00}";
        }
    }
}
