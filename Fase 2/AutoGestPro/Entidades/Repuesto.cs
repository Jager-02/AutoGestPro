namespace AutoGestPro.Entidades
{
    public class Repuesto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Detalles { get; set; }
        public double Costo { get; set; }

        public Repuesto(int id, string nombre, string detalles, double costo)
        {
            Id = id;
            Nombre = nombre;
            Detalles = detalles;
            Costo = costo;
        }

        public override string ToString()
        {
            return $"{Id}: {Nombre} - {Costo}";
        }
    }


}