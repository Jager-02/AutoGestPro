using Gtk;
using AutoGestPro.Core;
using AutoGestPro.Entidades;
using AutoGestPro.Estructuras.ListaDoblementeEnlazada;

namespace AutoGestPro.Interfaces
{
    public class ServiciosTablaWindow : Window
    {
        private EstructuraDatos sistema;
        private TreeView treeview;
        private ListStore listStore;
        private ComboBoxText comboRecorrido;

        public ServiciosTablaWindow(EstructuraDatos sistema) : base("Servicios del Usuario")
        {
            this.sistema = sistema;

            SetDefaultSize(600, 400);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox(false, 10);

            Label titulo = new Label("<b><span size='large'>🛠️ Servicios Realizados</span></b>");
            titulo.UseMarkup = true;
            vbox.PackStart(titulo, false, false, 5);

            comboRecorrido = new ComboBoxText();
            comboRecorrido.AppendText("PreOrden");
            comboRecorrido.AppendText("InOrden");
            comboRecorrido.AppendText("PostOrden");
            comboRecorrido.Active = 1;
            comboRecorrido.Changed += (s, e) => CargarServicios();

            vbox.PackStart(comboRecorrido, false, false, 5);

            ScrolledWindow scroll = new ScrolledWindow();
            treeview = new TreeView();
            scroll.Add(treeview);
            vbox.PackStart(scroll, true, true, 5);

            ConfigurarTabla();
            CargarServicios();

            Add(vbox);
            ShowAll();
        }

        private void ConfigurarTabla()
        {
            listStore = new ListStore(typeof(int), typeof(int), typeof(string), typeof(double));
            treeview.Model = listStore;

            treeview.AppendColumn("ID Servicio", new CellRendererText(), "text", 0);
            treeview.AppendColumn("ID Vehículo", new CellRendererText(), "text", 1);
            treeview.AppendColumn("Detalles", new CellRendererText(), "text", 2);
            treeview.AppendColumn("Costo", new CellRendererText(), "text", 3);
        }

        private unsafe void CargarServicios()
        {
            listStore.Clear();

            int idUsuario = sistema.ObtenerIdUsuarioActual();

            var servicios = comboRecorrido.ActiveText switch
            {
                "PreOrden" => sistema.Servicios.ObtenerPreOrden(),
                "PostOrden" => sistema.Servicios.ObtenerPostOrden(),
                _ => sistema.Servicios.ObtenerInOrden()
            };

            AutoGestPro.Estructuras.ListaDoblementeEnlazada.Node* actual = sistema.Vehiculos.ObtenerCabeza();

            foreach (var servicio in servicios)
            {
                actual = sistema.Vehiculos.ObtenerCabeza();
                while (actual != null)
                {
                    if (actual->Id == servicio.IdVehiculo && actual->Id_Usuario == idUsuario)
                    {
                        listStore.AppendValues(servicio.Id, servicio.IdVehiculo, servicio.Detalles, servicio.Total);
                        break;
                    }
                    actual = actual->Next;
                }
            }
        }
    }
}
