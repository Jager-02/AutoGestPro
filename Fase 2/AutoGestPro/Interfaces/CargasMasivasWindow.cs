using Gtk;
using System;
using AutoGestPro.Core;
using AutoGestPro.Utils;

namespace AutoGestPro.Interfaces
{
    public unsafe class CargasMasivasWindow : Window
    {
        private EstructuraDatos sistema;

        public CargasMasivasWindow(EstructuraDatos sistema) : base("Cargas Masivas")
        {
            this.sistema = sistema;

            SetDefaultSize(350, 250);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            Label lblTitulo = new Label("<b><span size='large'>Cargas Masivas</span></b>");
            lblTitulo.UseMarkup = true;
            vbox.PackStart(lblTitulo, false, false, 10);

            Button btnUsuarios = new Button("📂 Cargar Usuarios");
            btnUsuarios.Clicked += (s, e) =>
            {
                CargaMasiva.CargarUsuarios("JSON/usuarios.json", sistema.Usuarios);
                MostrarMensaje("Usuarios cargados con éxito.");
            };

            Button btnVehiculos = new Button("📂 Cargar Vehículos");
            btnVehiculos.Clicked += (s, e) =>
            {
                CargaMasiva.CargarVehiculos("JSON/vehiculos.json", sistema.Vehiculos, sistema.Usuarios);
                MostrarMensaje("Vehículos cargados con éxito.");
            };

            Button btnRepuestos = new Button("📂 Cargar Repuestos");
            btnRepuestos.Clicked += (s, e) =>
            {
                CargaMasiva.CargarRepuestos("JSON/repuestos.json", sistema.RepuestosAVL);
                MostrarMensaje("Repuestos cargados con éxito.");
            };

            vbox.PackStart(btnUsuarios, false, false, 5);
            vbox.PackStart(btnVehiculos, false, false, 5);
            vbox.PackStart(btnRepuestos, false, false, 5);

            Add(vbox);
            ShowAll();
        }

        private void MostrarMensaje(string mensaje)
        {
            MessageDialog dialog = new MessageDialog(this,
                DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, mensaje);
            dialog.Run();
            dialog.Destroy();
        }
    }
}
