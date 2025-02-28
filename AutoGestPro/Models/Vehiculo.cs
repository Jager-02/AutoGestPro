namespace AutoGestPro.Models
{
    public class Vehiculo
    {
        public int ID { get; set; }
        public int ID_Usuario { get; set; }
        public string Marca { get; set; }
        public int Modelo { get; set; }
        public string Placa { get; set; }

        public Vehiculo(int id, int id_usuario, string marca, int modelo, string placa)
        {
            ID = id;
            ID_Usuario = id_usuario;
            Marca = marca;
            Modelo = modelo;
            Placa = placa;
        }

        public override string ToString()
        {
            return $"ID: {ID}, ID_Usuario: {ID_Usuario}, Marca: {Marca}, Modelo: {Modelo}, Placa: {Placa}";
        }
    }
}