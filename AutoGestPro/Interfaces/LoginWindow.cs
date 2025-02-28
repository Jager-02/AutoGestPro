using Gtk;
using System;

namespace AutoGestPro.Interfaces
{
    public class LoginWindow : Window
    {
        public LoginWindow() : base("AutoGest Pro - Inicio de Sesión")
        {
            // Ajustes de la ventana
            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Application.Quit();

            // Contenedor vertical (Box con orientación vertical)
            Box vbox = new Box(Orientation.Vertical, 5);
            Add(vbox);

            // Etiqueta y campo de entrada para el correo
            Label lblUsuario = new Label("Correo:");
            Entry entryUsuario = new Entry();
            vbox.PackStart(lblUsuario, false, false, 5);
            vbox.PackStart(entryUsuario, false, false, 5);

            // Etiqueta y campo de entrada para la contraseña
            Label lblPassword = new Label("Contraseña:");
            Entry entryPassword = new Entry();
            entryPassword.Visibility = false; // Oculta el texto para contraseñas
            vbox.PackStart(lblPassword, false, false, 5);
            vbox.PackStart(entryPassword, false, false, 5);

            // Botón de inicio de sesión
            Button btnLogin = new Button("Iniciar Sesión");
            vbox.PackStart(btnLogin, false, false, 5);

            // Evento del botón
            btnLogin.Clicked += (sender, e) =>
            {
                string usuario = entryUsuario.Text;
                string password = entryPassword.Text;

                // Validación básica de credenciales (usuario root)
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

                    // Aquí podrías abrir la ventana principal (MainWindow):
                    MainWindow mainWin = new MainWindow();
                    mainWin.Show();

                    // Oculta la ventana de login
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

            // Muestra todos los elementos de la ventana
            ShowAll();
        }
    }
}
