namespace AutoGestPro.Models
{
    public class Usuario
    {
        public int ID { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string contrsenia { get; set; }

        public Usuario(int id, string nombres, string apellidos, string correo, string contrsenia)
        {
            ID = id;
            Nombres = nombres;
            Apellidos = apellidos;
            Correo = correo;
            this.contrsenia = contrsenia;
        }

        // Sobrescribir ToString() para mostrar los datos del usuario
        public override string ToString()
        {
            return $"ID: {ID}\nNombres: {Nombres}\nApellidos: {Apellidos}\nCorreo: {Correo}\nContraseña: {contrsenia}";
        }
    }
}