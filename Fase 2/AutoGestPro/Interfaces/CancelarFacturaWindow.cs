using Gtk;
using AutoGestPro.Core;
using AutoGestPro.Entidades;
using AutoGestPro.Estructuras.ListaDoblementeEnlazada;

namespace AutoGestPro.Interfaces
{
    public class CancelarFacturaWindow : Window
    {
        private EstructuraDatos sistema;
        private TreeView treeview;
        private ListStore listStore;

        public CancelarFacturaWindow(EstructuraDatos sistema) : base("Cancelar Factura")
        {
            this.sistema = sistema;

            SetDefaultSize(500, 400);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox(false, 10);

            Label titulo = new Label("<b><span size='large'>❌ Cancelar Factura</span></b>");
            titulo.UseMarkup = true;
            vbox.PackStart(titulo, false, false, 5);

            listStore = new ListStore(typeof(int), typeof(int), typeof(string));
            treeview = new TreeView(listStore);

            treeview.AppendColumn("ID Factura", new CellRendererText(), "text", 0);
            treeview.AppendColumn("ID Servicio", new CellRendererText(), "text", 1);
            treeview.AppendColumn("Total", new CellRendererText(), "text", 2);

            ScrolledWindow scroll = new ScrolledWindow();
            scroll.Add(treeview);
            vbox.PackStart(scroll, true, true, 5);

            Button btnCancelar = new Button("❌ Cancelar Factura Seleccionada");
            btnCancelar.Clicked += OnCancelarFactura;
            vbox.PackStart(btnCancelar, false, false, 5);

            Add(vbox);
            CargarFacturas();
            ShowAll();
        }

        private unsafe void CargarFacturas()
        {
            listStore.Clear();
            int idUsuario = sistema.ObtenerIdUsuarioActual();

            foreach (var factura in sistema.Facturas.ListarTodo())
            {
                var servicio = sistema.Servicios.BuscarPorId(factura.IdServicio);
                if (servicio == null) continue;

                AutoGestPro.Estructuras.ListaDoblementeEnlazada.Node* actual = sistema.Vehiculos.ObtenerCabeza();
                while (actual != null)
                {
                    if (actual->Id == servicio.IdVehiculo && actual->Id_Usuario == idUsuario)
                    {
                        listStore.AppendValues(factura.Id, factura.IdServicio, $"Q{factura.Total:0.00}");
                        break;
                    }
                    actual = actual->Next;
                }
            }
        }

        private void OnCancelarFactura(object? sender, EventArgs e)
        {
            if (!treeview.Selection.GetSelected(out TreeIter iter))
            {
                MostrarError("Por favor, selecciona una factura.");
                return;
            }

            int idFactura = (int)listStore.GetValue(iter, 0);

            var confirm = new MessageDialog(this, DialogFlags.Modal, MessageType.Question, ButtonsType.YesNo,
                $"¿Deseas cancelar la factura #{idFactura}?");
            var response = (ResponseType)confirm.Run();
            confirm.Destroy();

            if (response == ResponseType.Yes)
            {
                sistema.Facturas.Eliminar(idFactura);
                MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                    "✅ Factura cancelada correctamente.");
                msg.Run();
                msg.Destroy();
                CargarFacturas();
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
