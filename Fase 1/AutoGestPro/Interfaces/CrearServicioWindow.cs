using Gtk;
using System;
using AutoGestPro.Business;
using AutoGestPro.Models;

namespace AutoGestPro.Interfaces
{
    public class CrearServicioWindow : Window
    {
        private MainWindow parent;
        private ServicioManager servicioManager;
        private FacturaManager facturaManager;
        private BitacoraManager bitacoraManager;

        public CrearServicioWindow(MainWindow parent, ServicioManager servicioManager, FacturaManager facturaManager, BitacoraManager bitacoraManager)
            : base("Crear Servicio")
        {
            this.parent = parent;
            this.servicioManager = servicioManager;
            this.facturaManager = facturaManager;
            this.bitacoraManager = bitacoraManager;

            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => { parent.Show(); Hide(); };

            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // ID
            Box hboxId = new Box(Orientation.Horizontal, 5);
            Label lblId = new Label("ID:");
            Entry entryId = new Entry();
            hboxId.PackStart(lblId, false, false, 5);
            hboxId.PackStart(entryId, true, true, 5);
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

            Button btnGuardar = new Button("Guardar");
            vbox.PackStart(btnGuardar, false, false, 5);
            btnGuardar.Clicked += (sender, e) =>
            {
                int id = int.Parse(entryId.Text);
                int idRepuesto = int.Parse(entryRepuesto.Text);
                int idVehiculo = int.Parse(entryVehiculo.Text);
                string detalles = entryDetalles.Text;
                double costo = double.Parse(entryCosto.Text);

                Servicio servicio = new Servicio(id, idRepuesto, idVehiculo, detalles, costo);
                servicioManager.AgregarServicio(servicio);

                // Suponiendo que para la factura se ingresa el costo del repuesto aparte
                Console.Write("Ingrese costo del repuesto: ");
                double costoRepuesto = double.Parse(Console.ReadLine() ?? "0");
                double total = costo + costoRepuesto;
                Factura factura = new Factura(id, id, total);
                facturaManager.AgregarFactura(factura);

                // Actualizar la bitácora
                bitacoraManager.ActualizarBitacora(idVehiculo, idRepuesto, id);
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
