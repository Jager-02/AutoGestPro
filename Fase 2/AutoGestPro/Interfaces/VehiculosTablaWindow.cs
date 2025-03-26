using Gtk;
using System;
using AutoGestPro.Entidades;
using AutoGestPro.Core;
using ListaNode = AutoGestPro.Estructuras.ListaDoblementeEnlazada.Node;

namespace AutoGestPro.Interfaces
{
    public unsafe class VehiculosTablaWindow : Window
    {
        private EstructuraDatos sistema;
        private TreeView treeView;
        private ListStore listStore;

        public VehiculosTablaWindow(EstructuraDatos sistema) : base("Vehículos Registrados")
        {
            this.sistema = sistema;

            SetDefaultSize(600, 400);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            treeView = new TreeView();
            listStore = new ListStore(typeof(string), typeof(string), typeof(string), typeof(int), typeof(string));
            treeView.Model = listStore;

            treeView.AppendColumn("ID", new CellRendererText(), "text", 0);
            treeView.AppendColumn("ID Usuario", new CellRendererText(), "text", 1);
            treeView.AppendColumn("Marca", new CellRendererText(), "text", 2);
            treeView.AppendColumn("Modelo", new CellRendererText(), "text", 3);
            treeView.AppendColumn("Placa", new CellRendererText(), "text", 4);

            ScrolledWindow scroll = new ScrolledWindow();
            scroll.Add(treeView);
            vbox.PackStart(scroll, true, true, 5);

            Button btnEditar = new Button("✏️ Editar Vehículo Seleccionado");
            btnEditar.Clicked += OnEditarClicked;
            vbox.PackStart(btnEditar, false, false, 5);

            Add(vbox);
            MostrarVehiculos();
            ShowAll();
        }

        private void MostrarVehiculos()
        {
            listStore.Clear();

            foreach (var veh in sistema.Vehiculos.ObtenerTodos())
            {
                listStore.AppendValues(
                    veh.Id.ToString(),
                    veh.IdUsuario.ToString(),
                    veh.Marca,
                    veh.Modelo,
                    veh.Placa
                );
            }
        }

        private void OnEditarClicked(object? sender, EventArgs e)
        {
            if (treeView.Selection.GetSelected(out TreeIter iter))
            {
                int id = int.Parse((string)listStore.GetValue(iter, 0));

                // ✅ Buscar nodo directamente por ID (devuelve Node*)
                ListaNode* nodo = sistema.Vehiculos.Buscar(id);

                if (nodo != null)
                {
                    new EditarVehiculoWindow(nodo, () =>
                    {
                        MostrarVehiculos(); // Actualizar tabla después de editar
                    });
                }
            }
            else
            {
                MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Warning, ButtonsType.Ok,
                    "Por favor selecciona un vehículo.");
                msg.Run();
                msg.Destroy();
            }
        }
    }
}
