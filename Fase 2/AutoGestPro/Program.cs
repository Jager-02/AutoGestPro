using Gtk;
using AutoGestPro.Core;
using AutoGestPro.Interfaces;
using AutoGestPro.Utils;

class Program
{
    static void Main(string[] args)
    {
        Application.Init();

        var sistema = new EstructuraDatos();

        // Cargar datos antes de mostrar login
        CargaMasiva.CargarUsuarios("JSON/usuarios.json", sistema.Usuarios);

        var win = new LoginWindow(sistema);
        win.Show();

        Application.Run();
    }
}
