// Program.cs
using System;
using AutoGestPro.Core;
using Gtk;

namespace AutoGestPro
{
    class Program
    {
        public static EstructuraDatos sistema = new EstructuraDatos();

        static void Main(string[] args)
        {
            // Crear usuario administrador por defecto utilizando Blockchain
            sistema.Usuarios.InsertarUsuario(new Entidades.Usuario
            {
                Id = 0,
                Correo = "admin@usac.com",
                Contrasenia = "admin123",
                Nombres = "Admin",
                Apellidos = "General",
                Edad = 35
            });

            Application.Init();
            new Interfaz.LoginWindow(sistema);
            Application.Run();
        }
    }
}
