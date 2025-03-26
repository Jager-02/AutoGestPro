namespace AutoGestPro.Entidades
{
    public class Servicio
    {
        public int Id { get; set; }
        public int IdRepuesto { get; set; }
        public int IdVehiculo { get; set; }
        public string Detalles { get; set; }
        public double Costo { get; set; }

        public Servicio(int id, int idRepuesto, int idVehiculo, string detalles, double costo)
        {
            Id = id;
            IdRepuesto = idRepuesto;
            IdVehiculo = idVehiculo;
            Detalles = detalles;
            Costo = costo;
        }

        public override string ToString()
        {
            return $"Servicio {Id} - Vehículo {IdVehiculo} / Repuesto {IdRepuesto} - Q{Costo}";
        }
    }
}
