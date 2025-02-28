using Gtk;
using System;

namespace AutoGestPro.Interfaces
{
    public class EditarUsuarioWindow : Window
    {
        public EditarUsuarioWindow() : base("Editar de Usuario")
        {
            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Hide();

            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // ID + Botón Buscar
            Box hboxId = new Box(Orientation.Horizontal, 5);
            Label lblId = new Label("Id:");
            Entry entryId = new Entry();
            Button btnBuscar = new Button("Buscar");
            hboxId.PackStart(lblId, false, false, 5);
            hboxId.PackStart(entryId, true, true, 5);
            hboxId.PackStart(btnBuscar, false, false, 5);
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

            // Botón Actualizar
            Button btnActualizar = new Button("Actualizar");
            vbox.PackStart(btnActualizar, false, false, 5);

            // Evento buscar
            btnBuscar.Clicked += (sender, e) =>
            {
                Console.WriteLine($"Buscando usuario con ID: {entryId.Text}");
                // Aquí llamas a tu UserManager para buscar y luego rellenas los campos
                // Ejemplo:
                // var user = userManager.FindById(int.Parse(entryId.Text));
                // if (user != null) { entryNombres.Text = user.Nombres; ... }
            };

            // Evento actualizar
            btnActualizar.Clicked += (sender, e) =>
            {
                Console.WriteLine("Actualizando usuario...");
                // Lógica para actualizar
            };

            ShowAll();
        }
    }
}
