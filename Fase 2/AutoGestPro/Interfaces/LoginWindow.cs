using Gtk;
using AutoGestPro.Core;
using System;
using AutoGestPro.Entidades;

namespace AutoGestPro.Interfaces

{
    public class LoginWindow : Window
    {
        private Entry entryCorreo;
        private Entry entryContrasenia;
        private EstructuraDatos sistema;

        public LoginWindow(EstructuraDatos sistema) : base("Login - AutoGest Pro")
        {
            this.sistema = sistema;
            SetDefaultSize(300, 200);
            SetPosition(WindowPosition.Center);
            DeleteEvent += delegate { Application.Quit(); };

            VBox vbox = new VBox(false, 8);
            Add(vbox);

            Label lblCorreo = new Label("Correo:");
            entryCorreo = new Entry();

            Label lblContrasenia = new Label("Contraseña:");
            entryContrasenia = new Entry { Visibility = false };

            Button btnLogin = new Button("Ingresar");
            btnLogin.Clicked += OnLoginClicked;

            vbox.PackStart(lblCorreo, false, false, 0);
            vbox.PackStart(entryCorreo, false, false, 0);
            vbox.PackStart(lblContrasenia, false, false, 0);
            vbox.PackStart(entryContrasenia, false, false, 0);
            vbox.PackStart(btnLogin, false, false, 10);

            ShowAll();
        }

        private void OnLoginClicked(object sender, EventArgs e)
        {
            string correo = entryCorreo.Text.Trim();
            string contrasenia = entryContrasenia.Text.Trim();

            var usuario = sistema.Usuarios.Buscar(u =>
                u.Correo.Equals(correo, StringComparison.OrdinalIgnoreCase)
                && u.Contrasenia == contrasenia
            );

            if (usuario != null)
            {
                //Regresar a "admin@usac.com" luego de terminar las pruebas
                sistema.UsuarioActual = usuario.Correo;
                sistema.Sesiones.Add(new Sesion(sistema.UsuarioActual));

                if (usuario.Correo.Equals("admin@usac.com", StringComparison.OrdinalIgnoreCase))
                {
                    MessageDialog dialog = new MessageDialog(this,
                        DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                        $"🔐 Acceso administrador concedido. ¡Bienvenido, {usuario.Nombres}!");
                    dialog.Run();
                    dialog.Destroy();

                    new MenuAdmin(sistema);
                    Hide();
                }
                else
                {
                    MessageDialog dialog = new MessageDialog(this,
                        DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                        $"👤 Bienvenido, {usuario.Nombres}.");
                    dialog.Run();
                    dialog.Destroy();

                    new MenuUsuario(sistema);
                    Hide();
                }
            }
            else
            {
                MessageDialog dialog = new MessageDialog(this,
                    DialogFlags.Modal, MessageType.Error, ButtonsType.Ok,
                    "❌ Correo o contraseña incorrectos.");
                dialog.Run();
                dialog.Destroy();
            }
        }

    }
}
