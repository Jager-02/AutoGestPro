using System;
using Gtk;
using AutoGestPro.Interfaces; // Para acceder a la clase LoginWindow

namespace AutoGestPro
{
    class Program
    {
        static void Main(string[] args)
        {
            // Inicializa la aplicación GTK
            Application.Init();

            // Crea e instancia la ventana de login
            LoginWindow login = new LoginWindow();
            login.Show();

            // Inicia el ciclo de eventos de la aplicación
            Application.Run();
        }
    }
}

// Comentario para que no se cierre en vscode