using Gtk;
using System;
using AutoGestPro.Business;
using AutoGestPro.Models;

namespace AutoGestPro.Interfaces
{
    public class IngresoRepuestoWindow : Window
    {
        private MainWindow parent;
        private RepuestoManager repuestoManager;

        public IngresoRepuestoWindow(MainWindow parent, RepuestoManager repuestoManager) : base("Ingreso de Repuesto")
        {
            this.parent = parent;
            this.repuestoManager = repuestoManager;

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

            // Nombre del repuesto
            Box hboxNombre = new Box(Orientation.Horizontal, 5);
            Label lblNombre = new Label("Nombre Repuesto:");
            Entry entryNombre = new Entry();
            hboxNombre.PackStart(lblNombre, false, false, 5);
            hboxNombre.PackStart(entryNombre, true, true, 5);
            vbox.PackStart(hboxNombre, false, false, 5);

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

            // Botón Guardar
            Button btnGuardar = new Button("Guardar");
            vbox.PackStart(btnGuardar, false, false, 5);
            btnGuardar.Clicked += (sender, e) =>
            {
                try
                {
                    int id = int.Parse(entryId.Text);
                    string nombre = entryNombre.Text;
                    string detalles = entryDetalles.Text;
                    double costo = double.Parse(entryCosto.Text);

                    Repuesto repuesto = new Repuesto(id, nombre, detalles, costo);
                    repuestoManager.AddRepuesto(repuesto);
                    Console.WriteLine("Repuesto guardado exitosamente.");

                    // Imprimir en consola todos los repuestos almacenados
                    repuestoManager.ShowRepuestos();

                    MessageDialog md = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Info,
                        ButtonsType.Ok,
                        "Repuesto guardado exitosamente."
                    );
                    md.Run();
                    md.Destroy();

                    // Limpiar los campos para facilitar una nueva entrada
                    entryId.Text = "";
                    entryNombre.Text = "";
                    entryDetalles.Text = "";
                    entryCosto.Text = "";
                }
                catch (Exception ex)
                {
                    MessageDialog mdError = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "Error al guardar repuesto: " + ex.Message
                    );
                    mdError.Run();
                    mdError.Destroy();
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
