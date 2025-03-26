namespace AutoGestPro.Entidades
{
    public class Factura
    {
        public int Id { get; set; }
        public int IdServicio { get; set; }
        public double Total { get; set; }

        public Factura(int id, int idServicio, double total)
        {
            Id = id;
            IdServicio = idServicio;
            Total = total;
        }

        public override string ToString()
        {
            return $"Factura {Id} - Servicio {IdServicio} - Total: Q{Total}";
        }
    }
}
