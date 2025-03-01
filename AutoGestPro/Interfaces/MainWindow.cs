using System;
using Gtk;
using AutoGestPro.Business;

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

            // Agregar una imagen en la parte superior (opcional, ajusta la ruta o quítala si no la necesitas)
            Image logo = new Image("E:/EDD/EDD-1S2025-202006625/AutoGestPro/imagenes/carro.png");
            vbox.PackStart(logo, false, false, 5);

            // Contenedor horizontal para dividir en dos columnas
            Box hboxMain = new Box(Orientation.Horizontal, 10);
            vbox.PackStart(hboxMain, true, true, 5);

            // Columna izquierda: Opciones generales
            Box vboxIzq = new Box(Orientation.Vertical, 10);
            hboxMain.PackStart(vboxIzq, true, true, 5);

            // Etiqueta para la columna izquierda
            Label lblGeneral = new Label("<b>Opciones Generales</b>");
            lblGeneral.UseMarkup = true;
            vboxIzq.PackStart(lblGeneral, false, false, 5);

            // Botón: Cargas Masivas
            Button btnCargasMasivas = new Button("Cargas Masivas");
            btnCargasMasivas.SetSizeRequest(260, 40);
            vboxIzq.PackStart(btnCargasMasivas, false, false, 5);
            btnCargasMasivas.Clicked += (sender, e) =>
            {
                // Abre la ventana de CargaMasivaWindow
                CargaMasivaWindow cmWindow = new CargaMasivaWindow(this, userManager, vehicleManager, repuestoManager);
                cmWindow.Show();
                Hide();
            };

            // Botón: Gestión de Usuarios
            Button btnGestionUsuarios = new Button("Gestión de Usuarios");
            btnGestionUsuarios.SetSizeRequest(260, 40);
            vboxIzq.PackStart(btnGestionUsuarios, false, false, 5);
            btnGestionUsuarios.Clicked += (sender, e) =>
            {
                // Abre la ventana de EditarUsuarioWindow
                EditarUsuarioWindow euWindow = new EditarUsuarioWindow(this, userManager);
                euWindow.Show();
                Hide();
            };

            // Botón: Cancelar Factura
            Button btnCancelarFactura = new Button("Cancelar Factura");
            btnCancelarFactura.SetSizeRequest(260, 40);
            vboxIzq.PackStart(btnCancelarFactura, false, false, 5);
            btnCancelarFactura.Clicked += (sender, e) =>
            {
                // Abre la ventana de FacturacionWindow, pasando FacturaManager
                FacturacionWindow factWindow = new FacturacionWindow(this, facturaManager);
                factWindow.Show();
                Hide();
            };

            // Botón: Cerrar Sesión
            Button btnCerrarSesion = new Button("Cerrar Sesión");
            btnCerrarSesion.SetSizeRequest(260, 40);
            vboxIzq.PackStart(btnCerrarSesion, false, false, 5);
            btnCerrarSesion.Clicked += (sender, e) =>
            {
                // Vuelve a la ventana de login
                parent.Show();
                Hide();
            };

            // Columna derecha: Ingreso Manual
            Box vboxDer = new Box(Orientation.Vertical, 10);
            hboxMain.PackStart(vboxDer, true, true, 5);

            // Etiqueta para la columna derecha
            Label lblIngresoManual = new Label("<b>Ingreso Manual</b>");
            lblIngresoManual.UseMarkup = true;
            vboxDer.PackStart(lblIngresoManual, false, false, 5);

            // Botón: Ingreso Individual (Usuarios)
            Button btnIngresoIndividual = new Button("Ingreso Usuario");
            btnIngresoIndividual.SetSizeRequest(260, 40);
            vboxDer.PackStart(btnIngresoIndividual, false, false, 5);
            btnIngresoIndividual.Clicked += (sender, e) =>
            {
                // Abre la ventana IngresoUsuarioWindow
                IngresoUsuarioWindow iuWindow = new IngresoUsuarioWindow(this, userManager);
                iuWindow.Show();
                Hide();
            };

            // Botón: Ingreso Vehículo
            Button btnIngresoVehiculo = new Button("Ingreso Vehículo");
            btnIngresoVehiculo.SetSizeRequest(260, 40);
            vboxDer.PackStart(btnIngresoVehiculo, false, false, 5);
            btnIngresoVehiculo.Clicked += (sender, e) =>
            {
                // Abre la ventana IngresoVehiculoWindow
                IngresoVehiculoWindow ivWindow = new IngresoVehiculoWindow(this, vehicleManager);
                ivWindow.Show();
                Hide();
            };

            // Botón: Ingreso Repuesto
            Button btnIngresoRepuesto = new Button("Ingreso Repuesto");
            btnIngresoRepuesto.SetSizeRequest(260, 40);
            vboxDer.PackStart(btnIngresoRepuesto, false, false, 5);
            btnIngresoRepuesto.Clicked += (sender, e) =>
            {
                // Abre la ventana IngresoRepuestoWindow
                IngresoRepuestoWindow irWindow = new IngresoRepuestoWindow(this, repuestoManager);
                irWindow.Show();
                Hide();
            };

            // Botón: Ingreso Servicio
            // Llamamos a IngresoServicioWindow con 6 parámetros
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

            ShowAll();
        }
    }
}
