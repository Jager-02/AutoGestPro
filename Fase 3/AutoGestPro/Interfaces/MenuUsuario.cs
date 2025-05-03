using Gtk;
using AutoGestPro.Core;
using AutoGestPro.Entidades;
using AutoGestPro.Interfaces;

namespace AutoGestPro.Interfaces
{
    public class MenuUsuario : Window
    {
        private EstructuraDatos sistema;

        public MenuUsuario(EstructuraDatos sistema) : base("Menú Usuario")
        {
            this.sistema = sistema;

            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) =>
            {
                var sesion = sistema.Sesiones.LastOrDefault(s => s.Usuario == sistema.UsuarioActual && s.Salida == null);
                if (sesion != null)
                    sesion.CerrarSesion();

                new LoginWindow(sistema);
                Destroy();
            };

            VBox vbox = new VBox { Spacing = 10 };

            Label titulo = new Label("<b><span size='large'>🚗 Menú del Usuario</span></b>");
            titulo.UseMarkup = true;
            vbox.PackStart(titulo, false, false, 10);

            Button btnInsertarVehiculo = new Button("🚙 Insertar Vehículo");
            
            btnInsertarVehiculo.Clicked += (s, e) =>
            {
                new InsertarVehiculoWindow(sistema);
            };

            Button btnVerServicios = new Button("🧾 Visualización de Servicios");

            btnVerServicios.Clicked += (s, e) =>
            {
                new ServiciosTablaWindow(sistema);
            };

            Button btnVerFacturas = new Button("📄 Visualización de Facturas");

            btnVerFacturas.Clicked += (s, e) =>
            {
                new FacturasTablaWindowUsuario(sistema);
            };

            Button btnCancelarFactura = new Button("❌ Cancelar Facturas");

            btnCancelarFactura.Clicked += (s, e) =>
            {
                new CancelarFacturaWindow(sistema);
            };

            Button btnSalir = new Button("Salir");

            btnSalir.Clicked += (s, e) => CerrarSesion();

            vbox.PackStart(btnInsertarVehiculo, false, false, 5);
            vbox.PackStart(btnVerServicios, false, false, 5);
            vbox.PackStart(btnVerFacturas, false, false, 5);
            vbox.PackStart(btnCancelarFactura, false, false, 5);
            vbox.PackStart(btnSalir, false, false, 15);

            Add(vbox);
            ShowAll();
        }

        private void CerrarSesion()
        {
            var sesion = sistema.Sesiones.LastOrDefault(s => s.Usuario == sistema.UsuarioActual && s.Salida == null);
            if (sesion != null)
                sesion.CerrarSesion();

            new LoginWindow(sistema);
            Destroy(); // Cierra la ventana actual
        }
    }
}
