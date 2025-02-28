using Gtk;
using System;

namespace AutoGestPro.Interfaces
{
    public class CrearServicioWindow : Window
    {
        public CrearServicioWindow() : base("Crear Servicio")
        {
            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Hide();

            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // ID
            Box hboxId = new Box(Orientation.Horizontal, 5);
            // Crear los widgets
            Label lblId = new Label("ID:");
            Entry entryId = new Entry();
            // Agregar los widgets al hbox
            hboxId.PackStart(lblId, false, false, 5);
            hboxId.PackStart(entryId, true, true, 5);
            // Agregar el hbox al vbox
            vbox.PackStart(hboxId, false, false, 5);

            // Id_Repuesto
            Box hboxRepuesto = new Box(Orientation.Horizontal, 5);

            Label lblRepuesto = new Label("Id_Repuesto:");
            Entry entryRepuesto = new Entry();

            hboxRepuesto.PackStart(lblRepuesto, false, false, 5);
            hboxRepuesto.PackStart(entryRepuesto, true, true, 5);

            vbox.PackStart(hboxRepuesto, false, false, 5);

            // Id_Vehiculo
            Box hboxVehiculo = new Box(Orientation.Horizontal, 5);
            Label lblVehiculo = new Label("Id_Vehiculo:");
            Entry entryVehiculo = new Entry();
            hboxVehiculo.PackStart(lblVehiculo, false, false, 5);
            hboxVehiculo.PackStart(entryVehiculo, true, true, 5);
            vbox.PackStart(hboxVehiculo, false, false, 5);

            // Detalles
           Box hboxDetalles = new Box(Orientation.Horizontal, 5);
            Label lblDetalles = new Label("Detalles:");
            Entry entryDetalles = new Entry();
            hboxDetalles.PackStart(lblDetalles, false, false, 5);
            hboxDetalles.PackStart(entryDetalles, true, true, 5);
            vbox.PackStart(hboxDetalles, false, false, 5);

            // Costo
            Box hboxCosto = new Box(Orientation.Horizontal, 5);
            Label lblCosto = new Label("Costo:");
            Entry entryCosto = new Entry();
            hboxCosto.PackStart(lblCosto, false, false, 5);
            hboxCosto.PackStart(entryCosto, true, true, 5);
            vbox.PackStart(hboxCosto, false, false, 5);

            // Botón Guardar
            Button btnGuardar = new Button("Guardar");
            vbox.PackStart(btnGuardar, false, false, 5);

            btnGuardar.Clicked += (sender, e) =>
            {
                Console.WriteLine("Guardando nuevo servicio...");
                // Lógica para crear el servicio
            };

            ShowAll();
        }
    }
}
