using System;
using Gtk;
using AutoGestPro.Interfaces; // Para acceder a las otras ventanas

namespace AutoGestPro.Interfaces
{
    public class MainWindow : Window
    {
        public MainWindow() : base("AutoGest Pro - Menú Principal (Usuario Root)")
        {
            // Configuración de la ventana
            SetDefaultSize(300, 400);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Application.Quit();

            // Contenedor vertical para los botones
            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // Botón 1: Cargas Masivas
            Button btnCargasMasivas = new Button("Cargas Masivas");
            vbox.PackStart(btnCargasMasivas, false, false, 5);
            btnCargasMasivas.Clicked += (sender, e) =>
            {
                // Abre la ventana de Carga Masiva
                CargaMasivaWindow cmWindow = new CargaMasivaWindow();
                cmWindow.Show();
            };

            // Botón 2: Ingreso Individual
            Button btnIngresoIndividual = new Button("Ingreso Individual");
            vbox.PackStart(btnIngresoIndividual, false, false, 5);
            btnIngresoIndividual.Clicked += (sender, e) =>
            {
                // Abre la ventana para ingresar un usuario
                IngresoUsuarioWindow iuWindow = new IngresoUsuarioWindow();
                iuWindow.Show();
            };

            // Botón 3: Gestión de Usuarios
            Button btnGestionUsuarios = new Button("Gestión de Usuarios");
            vbox.PackStart(btnGestionUsuarios, false, false, 5);
            btnGestionUsuarios.Clicked += (sender, e) =>
            {
                // Abre la ventana para editar (o gestionar) usuarios
                EditarUsuarioWindow euWindow = new EditarUsuarioWindow();
                euWindow.Show();
            };

            // Botón 4: Generar Servicio
            Button btnGenerarServicio = new Button("Generar Servicio");
            vbox.PackStart(btnGenerarServicio, false, false, 5);
            btnGenerarServicio.Clicked += (sender, e) =>
            {
                // Abre la ventana para crear un servicio
                CrearServicioWindow csWindow = new CrearServicioWindow();
                csWindow.Show();
            };

            // Botón 5: Cancelar Factura
            Button btnCancelarFactura = new Button("Cancelar Factura");
            vbox.PackStart(btnCancelarFactura, false, false, 5);
            btnCancelarFactura.Clicked += (sender, e) =>
            {
                // Abre la ventana de facturación (o podrías crear una ventana específica para cancelar facturas)
                FacturacionWindow factWindow = new FacturacionWindow();
                factWindow.Show();
            };

            ShowAll();
        }
    }
}
