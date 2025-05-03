using Gtk;
using AutoGestPro.Entidades;
using AutoGestPro.Core;

namespace AutoGestPro.Interfaces
{
    public class InsertarVehiculoWindow : Window
    {
        private EstructuraDatos sistema;
        private Entry entryMarca;
        private Entry entryModelo;
        private Entry entryPlaca;

        public InsertarVehiculoWindow(EstructuraDatos sistema) : base("Insertar Vehículo")
        {
            this.sistema = sistema;

            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            Label titulo = new Label("<b><span size='large'>🚗 Registro de Vehículo</span></b>");
            titulo.UseMarkup = true;
            vbox.PackStart(titulo, false, false, 10);

            vbox.PackStart(new Label("Marca:"), false, false, 2);
            entryMarca = new Entry();
            vbox.PackStart(entryMarca, false, false, 2);

            vbox.PackStart(new Label("Modelo (Año):"), false, false, 2);
            entryModelo = new Entry();
            vbox.PackStart(entryModelo, false, false, 2);

            vbox.PackStart(new Label("Placa:"), false, false, 2);
            entryPlaca = new Entry();
            vbox.PackStart(entryPlaca, false, false, 2);

            Button btnGuardar = new Button("💾 Guardar Vehículo");
            btnGuardar.Clicked += OnGuardarVehiculo;
            vbox.PackStart(btnGuardar, false, false, 10);

            Add(vbox);
            ShowAll();
        }

        private void OnGuardarVehiculo(object? sender, EventArgs e)
        {
            string marca = entryMarca.Text.Trim();
            string modeloTexto = entryModelo.Text.Trim();
            string placa = entryPlaca.Text.Trim();

            if (string.IsNullOrEmpty(marca) || string.IsNullOrEmpty(modeloTexto) || string.IsNullOrEmpty(placa))
            {
                MostrarError("Todos los campos son obligatorios.");
                return;
            }

            if (!int.TryParse(modeloTexto, out int modelo))
            {
                MostrarError("El modelo debe ser un número válido.");
                return;
            }

            int idVehiculo = sistema.Vehiculos.GenerarNuevoId();
            int idUsuario = sistema.ObtenerIdUsuarioActual();

            Vehiculo vehiculo = new Vehiculo(idVehiculo, idUsuario, marca, modelo, placa);
            sistema.Vehiculos.Insertar(idVehiculo, idUsuario, marca, modelo, placa);

            MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                "✅ Vehículo registrado exitosamente.");
            msg.Run();
            msg.Destroy();
            Destroy();
        }

        private void MostrarError(string mensaje)
        {
            MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, mensaje);
            msg.Run();
            msg.Destroy();
        }
    }
}
