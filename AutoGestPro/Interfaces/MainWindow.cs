using System;
using Gtk;
using AutoGestPro.Interfaces;

namespace AutoGestPro.Interfaces
{
    public class MainWindow : Window
    {
        public MainWindow() : base("AutoGest Pro - Menú Principal (Usuario Root)")
        {
            SetDefaultSize(300, 400);
            SetPosition(WindowPosition.Center);

            // OJO: No cierres la app al cerrar esta ventana, porque abriremos ventanas secundarias
            DeleteEvent += (o, args) => Application.Quit();

            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // Botón 1: Cargas Masivas
            Button btnCargasMasivas = new Button("Cargas Masivas");
            vbox.PackStart(btnCargasMasivas, false, false, 5);
            btnCargasMasivas.Clicked += (sender, e) =>
            {
                // Creamos la ventana de carga masiva, pasándole la instancia de MainWindow
                CargaMasivaWindow cmWindow = new CargaMasivaWindow(this);
                cmWindow.Show();
                Hide(); // Ocultamos la ventana principal
            };

            // Botón 2: Ingreso Individual
            Button btnIngresoIndividual = new Button("Ingreso Individual");
            vbox.PackStart(btnIngresoIndividual, false, false, 5);
            btnIngresoIndividual.Clicked += (sender, e) =>
            {
                IngresoUsuarioWindow iuWindow = new IngresoUsuarioWindow(this);
                iuWindow.Show();
                Hide();
            };

            // Botón 3: Gestión de Usuarios
            Button btnGestionUsuarios = new Button("Gestión de Usuarios");
            vbox.PackStart(btnGestionUsuarios, false, false, 5);
            btnGestionUsuarios.Clicked += (sender, e) =>
            {
                EditarUsuarioWindow euWindow = new EditarUsuarioWindow(this);
                euWindow.Show();
                Hide();
            };

            // Botón 4: Generar Servicio
            Button btnGenerarServicio = new Button("Generar Servicio");
            vbox.PackStart(btnGenerarServicio, false, false, 5);
            btnGenerarServicio.Clicked += (sender, e) =>
            {
                CrearServicioWindow csWindow = new CrearServicioWindow(this);
                csWindow.Show();
                Hide();
            };

            // Botón 5: Cancelar Factura
            Button btnCancelarFactura = new Button("Cancelar Factura");
            vbox.PackStart(btnCancelarFactura, false, false, 5);
            btnCancelarFactura.Clicked += (sender, e) =>
            {
                FacturacionWindow factWindow = new FacturacionWindow(this);
                factWindow.Show();
                Hide();
            };

            ShowAll();
        }
    }
}
