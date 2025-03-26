using Gtk;
using System;
using AutoGestPro.Entidades;

namespace AutoGestPro.Interfaces
{
    public class EditarUsuarioWindow : Window
    {
        private Usuario usuario;
        private Entry entryNombres;
        private Entry entryApellidos;
        private Entry entryCorreo;
        private SpinButton spinEdad;
        private Entry entryContrasenia;
        private System.Action onUpdateCallback;


        public EditarUsuarioWindow(Usuario usuario, System.Action onUpdateCallback) : base("Editar Usuario")
        {
            this.usuario = usuario;
            this.onUpdateCallback = onUpdateCallback;

            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            // Campos
            entryNombres = new Entry(usuario.Nombres);
            entryApellidos = new Entry(usuario.Apellidos);
            entryCorreo = new Entry(usuario.Correo);
            spinEdad = new SpinButton(0, 120, 1) { Value = usuario.Edad };
            entryContrasenia = new Entry(usuario.Contrasenia);

            vbox.PackStart(new Label("Nombres:"), false, false, 2);
            vbox.PackStart(entryNombres, false, false, 2);
            vbox.PackStart(new Label("Apellidos:"), false, false, 2);
            vbox.PackStart(entryApellidos, false, false, 2);
            vbox.PackStart(new Label("Correo:"), false, false, 2);
            vbox.PackStart(entryCorreo, false, false, 2);
            vbox.PackStart(new Label("Edad:"), false, false, 2);
            vbox.PackStart(spinEdad, false, false, 2);
            vbox.PackStart(new Label("Contraseña:"), false, false, 2);
            vbox.PackStart(entryContrasenia, false, false, 2);

            Button btnGuardar = new Button("💾 Guardar Cambios");
            btnGuardar.Clicked += OnGuardarClicked;
            vbox.PackStart(btnGuardar, false, false, 10);

            Add(vbox);
            ShowAll();
        }

        private void OnGuardarClicked(object sender, EventArgs e)
        {
            usuario.Nombres = entryNombres.Text.Trim();
            usuario.Apellidos = entryApellidos.Text.Trim();
            usuario.Correo = entryCorreo.Text.Trim();
            usuario.Edad = (int)spinEdad.Value;
            usuario.Contrasenia = entryContrasenia.Text.Trim();

            MessageDialog msg = new MessageDialog(this,
                DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, "✅ Usuario actualizado correctamente.");
            msg.Run();
            msg.Destroy();

            onUpdateCallback?.Invoke();
            Destroy();
        }
    }
}
