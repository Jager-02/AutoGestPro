using System;
using Gtk;
using AutoGestPro.Business;
using AutoGestPro.Reportes; // Para GraphvizGenerator

namespace AutoGestPro.Interfaces
{
    public class MainWindow : Window
    {
        private LoginWindow parent;
        private UserManager userManager;
        private VehicleManager vehicleManager;
        private RepuestoManager repuestoManager;
        private ServicioManager servicioManager;
        private FacturaManager facturaManager;
        private BitacoraManager bitacoraManager;

        public MainWindow(LoginWindow parent) : base("AutoGest Pro - Menú Principal (Usuario Root)")
        {
            this.parent = parent;
            
            // Instanciar los managers
            userManager = new UserManager();
            vehicleManager = new VehicleManager();
            repuestoManager = new RepuestoManager();
            servicioManager = new ServicioManager();
            facturaManager = new FacturaManager();
            bitacoraManager = new BitacoraManager(1);

            SetDefaultSize(600, 550);
            SetPosition(WindowPosition.Center);
            
            // Al cerrar esta ventana, se muestra la ventana de login
            DeleteEvent += (o, args) => 
            { 
                parent.Show(); 
                Hide(); 
            };

            // Contenedor principal vertical
            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // Imagen superior (opcional)
            Image logo = new Image("E:/EDD/EDD-1S2025-202006625/AutoGestPro/imagenes/carro.png");
            vbox.PackStart(logo, false, false, 5);

            // Contenedor horizontal para dividir en dos columnas
            Box hboxMain = new Box(Orientation.Horizontal, 10);
            vbox.PackStart(hboxMain, true, true, 5);

            // Columna izquierda: Opciones generales
            Box vboxIzq = new Box(Orientation.Vertical, 10);
            hboxMain.PackStart(vboxIzq, true, true, 5);

            Label lblGeneral = new Label("<b>Opciones Generales</b>");
            lblGeneral.UseMarkup = true;
            vboxIzq.PackStart(lblGeneral, false, false, 5);

            Button btnCargasMasivas = new Button("Cargas Masivas");
            btnCargasMasivas.SetSizeRequest(260, 40);
            vboxIzq.PackStart(btnCargasMasivas, false, false, 5);
            btnCargasMasivas.Clicked += (sender, e) =>
            {
                CargaMasivaWindow cmWindow = new CargaMasivaWindow(this, userManager, vehicleManager, repuestoManager);
                cmWindow.Show();
                Hide();
            };

            Button btnGestionUsuarios = new Button("Gestión de Usuarios");
            btnGestionUsuarios.SetSizeRequest(260, 40);
            vboxIzq.PackStart(btnGestionUsuarios, false, false, 5);
            btnGestionUsuarios.Clicked += (sender, e) =>
            {
                EditarUsuarioWindow euWindow = new EditarUsuarioWindow(this, userManager);
                euWindow.Show();
                Hide();
            };

            Button btnCancelarFactura = new Button("Cancelar Factura");
            btnCancelarFactura.SetSizeRequest(260, 40);
            vboxIzq.PackStart(btnCancelarFactura, false, false, 5);
            btnCancelarFactura.Clicked += (sender, e) =>
            {
                FacturacionWindow factWindow = new FacturacionWindow(this, facturaManager);
                factWindow.Show();
                Hide();
            };

            Button btnCerrarSesion = new Button("Cerrar Sesión");
            btnCerrarSesion.SetSizeRequest(260, 40);
            vboxIzq.PackStart(btnCerrarSesion, false, false, 5);
            btnCerrarSesion.Clicked += (sender, e) =>
            {
                parent.Show();
                Hide();
            };

            // Columna derecha: Ingreso Manual + Reportes
            Box vboxDer = new Box(Orientation.Vertical, 10);
            hboxMain.PackStart(vboxDer, true, true, 5);

            Label lblIngresoManual = new Label("<b>Ingreso Manual</b>");
            lblIngresoManual.UseMarkup = true;
            vboxDer.PackStart(lblIngresoManual, false, false, 5);

            Button btnIngresoIndividual = new Button("Ingreso Usuario");
            btnIngresoIndividual.SetSizeRequest(260, 40);
            vboxDer.PackStart(btnIngresoIndividual, false, false, 5);
            btnIngresoIndividual.Clicked += (sender, e) =>
            {
                IngresoUsuarioWindow iuWindow = new IngresoUsuarioWindow(this, userManager);
                iuWindow.Show();
                Hide();
            };

            Button btnIngresoVehiculo = new Button("Ingreso Vehículo");
            btnIngresoVehiculo.SetSizeRequest(260, 40);
            vboxDer.PackStart(btnIngresoVehiculo, false, false, 5);
            btnIngresoVehiculo.Clicked += (sender, e) =>
            {
                IngresoVehiculoWindow ivWindow = new IngresoVehiculoWindow(this, vehicleManager);
                ivWindow.Show();
                Hide();
            };

            Button btnIngresoRepuesto = new Button("Ingreso Repuesto");
            btnIngresoRepuesto.SetSizeRequest(260, 40);
            vboxDer.PackStart(btnIngresoRepuesto, false, false, 5);
            btnIngresoRepuesto.Clicked += (sender, e) =>
            {
                IngresoRepuestoWindow irWindow = new IngresoRepuestoWindow(this, repuestoManager);
                irWindow.Show();
                Hide();
            };

            Button btnIngresoServicio = new Button("Ingreso Servicio");
            btnIngresoServicio.SetSizeRequest(260, 40);
            vboxDer.PackStart(btnIngresoServicio, false, false, 5);
            btnIngresoServicio.Clicked += (sender, e) =>
            {
                IngresoServicioWindow isWindow = new IngresoServicioWindow(
                    this,
                    servicioManager,
                    facturaManager,
                    bitacoraManager,
                    repuestoManager,
                    vehicleManager
                );
                isWindow.Show();
                Hide();
            };

            // Botón para generar reportes y gráficas
            Button btnGenerarReportes = new Button("Generar Reportes / Gráficas");
            btnGenerarReportes.SetSizeRequest(260, 40);
            vboxDer.PackStart(btnGenerarReportes, false, false, 5);
            btnGenerarReportes.Clicked += (sender, e) =>
            {
                // Instanciamos la clase GraphvizGenerator (en la carpeta Reportes)
                var generator = new GraphvizGenerator(
                    servicioManager,
                    vehicleManager,
                    repuestoManager,
                    userManager,
                    facturaManager,
                    bitacoraManager
                );
                generator.GenerarReportes();

                MessageDialog md = new MessageDialog(
                    this,
                    DialogFlags.Modal,
                    MessageType.Info,
                    ButtonsType.Ok,
                    "Reportes generados correctamente."
                );
                md.Run();
                md.Destroy();
            };

            ShowAll();
        }
    }
}
