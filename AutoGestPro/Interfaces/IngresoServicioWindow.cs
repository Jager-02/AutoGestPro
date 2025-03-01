using Gtk;
using System;
using AutoGestPro.Business;
using AutoGestPro.Models;

namespace AutoGestPro.Interfaces
{
    public class IngresoServicioWindow : Window
    {
        private MainWindow parent;
        private ServicioManager servicioManager;
        private FacturaManager facturaManager;
        private BitacoraManager bitacoraManager;
        private RepuestoManager repuestoManager;
        private VehicleManager vehicleManager;

        public IngresoServicioWindow(
            MainWindow parent,
            ServicioManager servicioManager,
            FacturaManager facturaManager,
            BitacoraManager bitacoraManager,
            RepuestoManager repuestoManager,
            VehicleManager vehicleManager)
            : base("Ingreso de Servicio")
        {
            this.parent = parent;
            this.servicioManager = servicioManager;
            this.facturaManager = facturaManager;
            this.bitacoraManager = bitacoraManager;
            this.repuestoManager = repuestoManager;
            this.vehicleManager = vehicleManager;

            SetDefaultSize(400, 350);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => { parent.Show(); Hide(); };

            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // Campo para ID del servicio
            Box hboxId = new Box(Orientation.Horizontal, 5);
            Label lblId = new Label("ID:");
            Entry entryId = new Entry();
            hboxId.PackStart(lblId, false, false, 5);
            hboxId.PackStart(entryId, true, true, 5);
            vbox.PackStart(hboxId, false, false, 5);

            // Campo para Id_Repuesto
            Box hboxRepuesto = new Box(Orientation.Horizontal, 5);
            Label lblRepuesto = new Label("Id_Repuesto:");
            Entry entryRepuesto = new Entry();
            hboxRepuesto.PackStart(lblRepuesto, false, false, 5);
            hboxRepuesto.PackStart(entryRepuesto, true, true, 5);
            vbox.PackStart(hboxRepuesto, false, false, 5);

            // Campo para Id_Vehiculo
            Box hboxVehiculo = new Box(Orientation.Horizontal, 5);
            Label lblVehiculo = new Label("Id_Vehiculo:");
            Entry entryVehiculo = new Entry();
            hboxVehiculo.PackStart(lblVehiculo, false, false, 5);
            hboxVehiculo.PackStart(entryVehiculo, true, true, 5);
            vbox.PackStart(hboxVehiculo, false, false, 5);

            // Campo para Detalles
            Box hboxDetalles = new Box(Orientation.Horizontal, 5);
            Label lblDetalles = new Label("Detalles:");
            Entry entryDetalles = new Entry();
            hboxDetalles.PackStart(lblDetalles, false, false, 5);
            hboxDetalles.PackStart(entryDetalles, true, true, 5);
            vbox.PackStart(hboxDetalles, false, false, 5);

            // Campo para Costo Servicio
            Box hboxCostoServicio = new Box(Orientation.Horizontal, 5);
            Label lblCostoServicio = new Label("Costo Servicio:");
            Entry entryCostoServicio = new Entry();
            hboxCostoServicio.PackStart(lblCostoServicio, false, false, 5);
            hboxCostoServicio.PackStart(entryCostoServicio, true, true, 5);
            vbox.PackStart(hboxCostoServicio, false, false, 5);

            // Botón Guardar
            Button btnGuardar = new Button("Guardar");
            vbox.PackStart(btnGuardar, false, false, 5);
            btnGuardar.Clicked += (sender, e) =>
            {
                try
                {
                    int id = int.Parse(entryId.Text);
                    int idRepuesto = int.Parse(entryRepuesto.Text);
                    int idVehiculo = int.Parse(entryVehiculo.Text);
                    string detalles = entryDetalles.Text;
                    double costoServicio = double.Parse(entryCostoServicio.Text);

                    // Validar repuesto
                    Repuesto? repuesto = repuestoManager.BuscarRepuesto(idRepuesto);
                    if (repuesto == null)
                    {
                        MessageDialog md = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            "Repuesto no encontrado. Verifique el ID e intente de nuevo."
                        );
                        md.Run();
                        md.Destroy();
                        return;
                    }

                    // Validar vehículo
                    Vehiculo? vehiculo = vehicleManager.BuscarVehiculo(idVehiculo);
                    if (vehiculo == null)
                    {
                        MessageDialog md = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Error,
                            ButtonsType.Ok,
                            "Vehículo no encontrado. Verifique el ID e intente de nuevo."
                        );
                        md.Run();
                        md.Destroy();
                        return;
                    }

                    // Crear y agregar el servicio
                    Servicio servicio = new Servicio(id, idRepuesto, idVehiculo, detalles, costoServicio);
                    servicioManager.AgregarServicio(servicio);

                    // Calcular el total
                    double total = costoServicio + repuesto.Costo;
                    Factura factura = new Factura(id, id, total);
                    facturaManager.AgregarFactura(factura);

                    // Actualizar bitácora
                    bitacoraManager.ActualizarBitacora(idVehiculo, idRepuesto, id);

                    // Imprimir en consola
                    Console.WriteLine("Servicio ingresado exitosamente.");
                    Console.WriteLine($"Servicio ID: {id}");
                    Console.WriteLine($"Vehículo: {vehiculo.Marca} {vehiculo.Modelo} ({vehiculo.Placa})");
                    Console.WriteLine($"Repuesto: {repuesto.Nombre_repuesto} - {repuesto.Detalles}");
                    Console.WriteLine($"Costo Servicio: {costoServicio}, Costo Repuesto: {repuesto.Costo}, Total: {total}");

                    // Mostrar en consola todos los servicios
                    servicioManager.MostrarServicios();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al ingresar servicio: " + ex.Message);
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
