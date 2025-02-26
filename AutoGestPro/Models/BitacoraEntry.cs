namespace AutoGestPro.Models
{
    // Cada entrada de la bitácora asocia un vehículo con un repuesto usado en un servicio.
    public class BitacoraEntry
    {
        public int IdVehiculo { get; set; }
        public int IdRepuesto { get; set; }
        public int ServicioID { get; set; }

        public BitacoraEntry(int idVehiculo, int idRepuesto, int servicioID)
        {
            IdVehiculo = idVehiculo;
            IdRepuesto = idRepuesto;
            ServicioID = servicioID;
        }
    }
}
