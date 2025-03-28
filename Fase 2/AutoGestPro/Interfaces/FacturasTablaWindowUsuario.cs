using Gtk;
using AutoGestPro.Core;
using AutoGestPro.Entidades;
using System.Collections.Generic;
using AutoGestPro.Estructuras.ListaDoblementeEnlazada;

namespace AutoGestPro.Interfaces
{
    public class FacturasTablaWindowUsuario : Window
    {
        private EstructuraDatos sistema;
        private TreeView tree;
        private ListStore store;

        public FacturasTablaWindowUsuario(EstructuraDatos sistema) : base("Mis Facturas")
        {
            this.sistema = sistema;

            SetDefaultSize(500, 400);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox();

            Label lblTitulo = new Label("<b><span size='large'>📄 Facturas del Usuario</span></b>");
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

        private unsafe void CargarFacturas()
        {
            store.Clear();
            int idUsuario = sistema.ObtenerIdUsuarioActual();
            List<Factura> facturas = sistema.Facturas.ListarTodo();

            foreach (var factura in facturas)
            {
                var servicio = sistema.Servicios.BuscarPorId(factura.IdServicio);
                if (servicio == null) continue;

                AutoGestPro.Estructuras.ListaDoblementeEnlazada.Node* actual = sistema.Vehiculos.ObtenerCabeza();
                while (actual != null)
                {
                    if (actual->Id == servicio.IdVehiculo && actual->Id_Usuario == idUsuario)
                    {
                        store.AppendValues(factura.Id, factura.IdServicio, $"Q{factura.Total:0.00}");
                        break;
                    }
                    actual = actual->Next;
                }
            }
        }

        private void OnVerDetalle(object? sender, System.EventArgs e)
        {
            if (tree.Selection.GetSelected(out TreeIter iter))
            {
                int idFactura = (int)store.GetValue(iter, 0);
                int idServicio = (int)store.GetValue(iter, 1);

                var servicio = sistema.Servicios.BuscarPorId(idServicio);
                if (servicio == null)
                {
                    MostrarError("No se encontró el servicio asociado.");
                    return;
                }

                var factura = sistema.Facturas.Buscar(idFactura);
                if (factura == null)
                {
                    MostrarError("No se encontró la factura.");
                    return;
                }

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
