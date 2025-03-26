using AutoGestPro.Estructuras;
using AutoGestPro.Estructuras.ListaSimple;
using AutoGestPro.Estructuras.ListaDoblementeEnlazada;


namespace AutoGestPro.Entidades
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public string Marca { get; set; }
        public int Modelo { get; set; }
        public string Placa { get; set; }

        public Vehiculo(int id, int idUsuario, string marca, int modelo, string placa)
        {
            Id = id;
            IdUsuario = idUsuario;
            Marca = marca;
            Modelo = modelo;
            Placa = placa;
        }

        public override string ToString()
        {
            return $"{Id}: {Marca} {Modelo} - {Placa}";
        }
    }
}