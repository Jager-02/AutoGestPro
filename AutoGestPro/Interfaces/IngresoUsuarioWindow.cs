using Gtk;
using System;

namespace AutoGestPro.Interfaces
{
    public class IngresoUsuarioWindow : Window
    {
        public IngresoUsuarioWindow() : base("Ingreso de Usuario")
        {
            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Hide();

            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // ID
            Box hboxId = new Box(Orientation.Horizontal, 5);
            Label lblId = new Label("Id:");
            Entry entryId = new Entry();
            hboxId.PackStart(lblId, false, false, 5);
            hboxId.PackStart(entryId, true, true, 5);
            vbox.PackStart(hboxId, false, false, 5);

            // Nombres
            Box hboxNombres = new Box(Orientation.Horizontal, 5);
            Label lblNombres = new Label("Nombres:");
            Entry entryNombres = new Entry();
            hboxNombres.PackStart(lblNombres, false, false, 5);
            hboxNombres.PackStart(entryNombres, true, true, 5);
            vbox.PackStart(hboxNombres, false, false, 5);

            // Apellidos
            Box hboxApellidos = new Box(Orientation.Horizontal, 5);
            Label lblApellidos = new Label("Apellidos:");
            Entry entryApellidos = new Entry();
            hboxApellidos.PackStart(lblApellidos, false, false, 5);
            hboxApellidos.PackStart(entryApellidos, true, true, 5);
            vbox.PackStart(hboxApellidos, false, false, 5);

            // Correo
            Box hboxCorreo = new Box(Orientation.Horizontal, 5);
            Label lblCorreo = new Label("Correo:");
            Entry entryCorreo = new Entry();
            hboxCorreo.PackStart(lblCorreo, false, false, 5);
            hboxCorreo.PackStart(entryCorreo, true, true, 5);
            vbox.PackStart(hboxCorreo, false, false, 5);

            // Contrasenia
            Box hboxPass = new Box(Orientation.Horizontal, 5);
            Label lblPass = new Label("Contrasenia:");
            Entry entryPass = new Entry();
            entryPass.Visibility = false; // Oculta el texto
            hboxPass.PackStart(lblPass, false, false, 5);
            hboxPass.PackStart(entryPass, true, true, 5);
            vbox.PackStart(hboxPass, false, false, 5);

            // Botón Guardar
            Button btnGuardar = new Button("Guardar");
            vbox.PackStart(btnGuardar, false, false, 5);

            btnGuardar.Clicked += (sender, e) =>
            {
                // Aquí llamas a la lógica para guardar el usuario
                Console.WriteLine("Guardando usuario...");
                Console.WriteLine($"ID: {entryId.Text}, Nombres: {entryNombres.Text}, Apellidos: {entryApellidos.Text}");
            };

            ShowAll();
        }
    }
}
