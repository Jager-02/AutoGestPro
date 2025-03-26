using Gtk;
using System;

namespace AutoGestPro.Interfaces
{
    public class LoginWindow : Window
    {
        public LoginWindow() : base("AutoGest Pro - Inicio de Sesión")
        {
            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            // Al cerrar esta ventana, salimos de la app
            DeleteEvent += (o, args) => Application.Quit();

            Box vbox = new Box(Orientation.Vertical, 5);
            Add(vbox);

            Label lblUsuario = new Label("Correo:");
            Entry entryUsuario = new Entry();
            vbox.PackStart(lblUsuario, false, false, 5);
            vbox.PackStart(entryUsuario, false, false, 5);

            Label lblPassword = new Label("Contraseña:");
            Entry entryPassword = new Entry();
            entryPassword.Visibility = false; // Oculta el texto
            vbox.PackStart(lblPassword, false, false, 5);
            vbox.PackStart(entryPassword, false, false, 5);

            // Botón "Iniciar Sesión"
            Button btnLogin = new Button("Iniciar Sesión");
            vbox.PackStart(btnLogin, false, false, 5);

            // Evento del botón "Iniciar Sesión"
            btnLogin.Clicked += (sender, e) =>
            {
                string usuario = entryUsuario.Text;
                string password = entryPassword.Text;

                if (usuario.Equals("root@gmail.com") && password.Equals("root123"))
                {
                    MessageDialog md = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Info,
                        ButtonsType.Ok,
                        "Inicio de sesión exitoso."
                    );
                    md.Run();
                    md.Destroy();

                    // Abrir la ventana principal y ocultar la de login
                    MainWindow mainWin = new MainWindow(this);
                    mainWin.Show();
                    Hide();
                }
                else
                {
                    MessageDialog md = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "Credenciales incorrectas."
                    );
                    md.Run();
                    md.Destroy();
                }
            };

            // Botón "Cerrar Programa"
            Button btnCerrarPrograma = new Button("Cerrar Programa");
            vbox.PackStart(btnCerrarPrograma, false, false, 5);

            btnCerrarPrograma.Clicked += (sender, e) =>
            {
                // Cierra la app por completo
                Application.Quit();
            };

            ShowAll();
        }
    }
}
