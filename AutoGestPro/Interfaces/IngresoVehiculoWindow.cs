using Gtk;
using System;
using AutoGestPro.Business;
using AutoGestPro.Models;

namespace AutoGestPro.Interfaces
{
    public class IngresoVehiculoWindow : Window
    {
        private MainWindow parent;
        private VehicleManager vehicleManager;

        public IngresoVehiculoWindow(MainWindow parent, VehicleManager vehicleManager) : base("Ingreso de Vehículo")
        {
            this.parent = parent;
            this.vehicleManager = vehicleManager;

            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => { parent.Show(); Hide(); };

            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // ID del vehículo
            Box hboxId = new Box(Orientation.Horizontal, 5);
            Label lblId = new Label("ID:");
            Entry entryId = new Entry();
            hboxId.PackStart(lblId, false, false, 5);
            hboxId.PackStart(entryId, true, true, 5);
            vbox.PackStart(hboxId, false, false, 5);

            // ID del usuario propietario
            Box hboxIdUsuario = new Box(Orientation.Horizontal, 5);
            Label lblIdUsuario = new Label("ID Usuario:");
            Entry entryIdUsuario = new Entry();
            hboxIdUsuario.PackStart(lblIdUsuario, false, false, 5);
            hboxIdUsuario.PackStart(entryIdUsuario, true, true, 5);
            vbox.PackStart(hboxIdUsuario, false, false, 5);

            // Marca
            Box hboxMarca = new Box(Orientation.Horizontal, 5);
            Label lblMarca = new Label("Marca:");
            Entry entryMarca = new Entry();
            hboxMarca.PackStart(lblMarca, false, false, 5);
            hboxMarca.PackStart(entryMarca, true, true, 5);
            vbox.PackStart(hboxMarca, false, false, 5);

            // Modelo (año)
            Box hboxModelo = new Box(Orientation.Horizontal, 5);
            Label lblModelo = new Label("Modelo:");
            Entry entryModelo = new Entry();
            hboxModelo.PackStart(lblModelo, false, false, 5);
            hboxModelo.PackStart(entryModelo, true, true, 5);
            vbox.PackStart(hboxModelo, false, false, 5);

            // Placa
            Box hboxPlaca = new Box(Orientation.Horizontal, 5);
            Label lblPlaca = new Label("Placa:");
            Entry entryPlaca = new Entry();
            hboxPlaca.PackStart(lblPlaca, false, false, 5);
            hboxPlaca.PackStart(entryPlaca, true, true, 5);
            vbox.PackStart(hboxPlaca, false, false, 5);

            // Botón Guardar
            Button btnGuardar = new Button("Guardar");
            vbox.PackStart(btnGuardar, false, false, 5);
            btnGuardar.Clicked += (sender, e) =>
            {
                try
                {
                    int id = int.Parse(entryId.Text);
                    int idUsuario = int.Parse(entryIdUsuario.Text);
                    string marca = entryMarca.Text;
                    int modelo = int.Parse(entryModelo.Text);
                    string placa = entryPlaca.Text;

                    Vehiculo vehiculo = new Vehiculo(id, idUsuario, marca, modelo, placa);
                    vehicleManager.InsertVehicle(vehiculo);
                    Console.WriteLine("Vehículo guardado exitosamente.");
                    
                    // Imprimir automáticamente en consola todos los vehículos almacenados
                    vehicleManager.ShowVehicles();

                    MessageDialog md = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Info,
                        ButtonsType.Ok,
                        "Vehículo guardado exitosamente."
                    );
                    md.Run();
                    md.Destroy();

                    // Limpiar los campos para facilitar una nueva entrada
                    entryId.Text = "";
                    entryIdUsuario.Text = "";
                    entryMarca.Text = "";
                    entryModelo.Text = "";
                    entryPlaca.Text = "";
                }
                catch (Exception ex)
                {
                    MessageDialog mdError = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "Error al guardar vehículo: " + ex.Message
                    );
                    mdError.Run();
                    mdError.Destroy();
                }
            };

            // Botón Regresar
            Button btnRegresar = new Button("Regresar");
            vbox.PackStart(btnRegresar, false, false, 5);
            btnRegresar.Clicked += (sender, e) =>
            {
                parent.Show();
                Hide();
            };

            ShowAll();
        }
    }
}
