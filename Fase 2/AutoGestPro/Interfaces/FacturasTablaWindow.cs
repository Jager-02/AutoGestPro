using Gtk;
using AutoGestPro.Core;
using AutoGestPro.Entidades;
using System.Collections.Generic;

namespace AutoGestPro.Interfaces
{
    public class FacturasTablaWindow : Window
    {
        private EstructuraDatos sistema;
        private TreeView tree;
        private ListStore store;

        public FacturasTablaWindow(EstructuraDatos sistema) : base("Facturas Generadas")
        {
            this.sistema = sistema;

            SetDefaultSize(500, 400);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox();

            Label lblTitulo = new Label("<b><span size='large'>📑 Facturas Generadas</span></b>");
            lblTitulo.UseMarkup = true;
            vbox.PackStart(lblTitulo, false, false, 5);

            store = new ListStore(typeof(int), typeof(int), typeof(string));

            tree = new TreeView(store);
            tree.AppendColumn("ID Factura", new CellRendererText(), "text", 0);
            tree.AppendColumn("ID Servicio", new CellRendererText(), "text", 1);
            tree.AppendColumn("Total", new CellRendererText(), "text", 2);

            ScrolledWindow scroll = new ScrolledWindow();
            scroll.Add(tree);
            vbox.PackStart(scroll, true, true, 5);

            Button btnVer = new Button("🧾 Ver Detalle");
            btnVer.Clicked += OnVerDetalle;
            vbox.PackStart(btnVer, false, false, 5);

            Add(vbox);
            CargarFacturas();
            ShowAll();
        }

        private void CargarFacturas()
        {
            store.Clear();
            List<Factura> facturas = sistema.Facturas.ListarTodo();

            foreach (var factura in facturas)
            {
                store.AppendValues(factura.Id, factura.IdServicio, $"Q{factura.Total:0.00}");
            }
        }

        private void OnVerDetalle(object? sender, System.EventArgs e)
        {
            if (tree.Selection.GetSelected(out TreeIter iter))
            {
                int idFactura = (int)store.GetValue(iter, 0);
                int idServicio = (int)store.GetValue(iter, 1);

                // Buscar el servicio para mostrar los repuestos
                var servicio = sistema.Servicios.BuscarPorId(idServicio);
                if (servicio == null)
                {
                    MostrarError("No se encontró el servicio asociado.");
                    return;
                }

                // Buscar la factura
                var factura = sistema.Facturas.Buscar(idFactura);
                if (factura == null)
                {
                    MostrarError("No se encontró la factura.");
                    return;
                }

                // Mostrar la ventana de factura
                new FacturaWindow(factura, servicio.Repuestos);
            }
            else
            {
                MostrarError("Por favor selecciona una factura.");
            }
        }

        private void MostrarError(string mensaje)
        {
            MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, mensaje);
            msg.Run();
            msg.Destroy();
        }
    }
}
