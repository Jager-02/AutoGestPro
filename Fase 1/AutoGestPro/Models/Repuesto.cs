using System.Text.Json.Serialization;

namespace AutoGestPro.Models
{
    public class Repuesto
    {
        public int ID { get; set; }
        
        [JsonPropertyName("Repuesto")]
        public string Nombre_repuesto { get; set; }
        
        public string Detalles { get; set; }
        public double Costo { get; set; }

        public Repuesto(int id, string nombre_repuesto, string detalles, double costo)
        {
            ID = id;
            Nombre_repuesto = nombre_repuesto;
            Detalles = detalles;
            Costo = costo;
        }
    }
}
