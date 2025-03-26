using Gtk;
using System;
using AutoGestPro.Core;

namespace AutoGestPro.Interfaces
{
    public class GestionEntidadesWindow : Window
    {
        private EstructuraDatos sistema;

        public GestionEntidadesWindow(EstructuraDatos sistema) : base("Gestión de Entidades")
        {
            this.sistema = sistema;

            SetDefaultSize(400, 250);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            Label lblTitulo = new Label("<b><span size='large'>Gestión de Usuarios y Vehículos</span></b>");
            lblTitulo.UseMarkup = true;
            vbox.PackStart(lblTitulo, false, false, 10);

            // Solo 2 botones: ver usuarios y ver vehículos
            Button btnVerUsuarios = new Button("👥 Ver Usuarios");
            btnVerUsuarios.Clicked += (s, e) =>
            {
                new UsuariosTablaWindow(sistema);
            };

            Button btnVerVehiculos = new Button("🚗 Ver Vehículos");
            btnVerVehiculos.Clicked += (s, e) =>
            {
                new VehiculosTablaWindow(sistema);
            };

            vbox.PackStart(btnVerUsuarios, false, false, 5);
            vbox.PackStart(btnVerVehiculos, false, false, 5);

            Add(vbox);
            ShowAll();
        }
    }
}
