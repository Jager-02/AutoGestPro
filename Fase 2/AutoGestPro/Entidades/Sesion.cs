using System;

namespace AutoGestPro.Entidades
{
    public class Sesion
    {
        public string Usuario { get; set; }
        public DateTime Entrada { get; set; }
        public DateTime? Salida { get; set; }

        public Sesion(string usuario)
        {
            Usuario = usuario;
            Entrada = DateTime.Now;
            Salida = null;
        }

        public void CerrarSesion()
        {
            Salida = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Usuario} | Entrada: {Entrada:yyyy-MM-dd HH:mm:ss.ff} | Salida: {(Salida.HasValue ? Salida.Value.ToString("yyyy-MM-dd HH:mm:ss.ff") : "activa")}";
        }
    }
}
