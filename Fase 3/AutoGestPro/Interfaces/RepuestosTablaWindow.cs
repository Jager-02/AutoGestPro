using Gtk;
using System;
using AutoGestPro.Entidades;
using AutoGestPro.Core;
using AutoGestPro.Estructuras.ArbolAVL;

namespace AutoGestPro.Interfaces
{
    public class RepuestosTablaWindow : Window
    {
        private EstructuraDatos sistema;
        private TreeView treeView;
        private ListStore listStore;
        private ComboBoxText comboOrden;

        public RepuestosTablaWindow(EstructuraDatos sistema) : base("Visualización de Repuestos")
        {
            this.sistema = sistema;

            SetDefaultSize(600, 450);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            Label lblTitulo = new Label("<b><span size='large'>Repuestos - Visualización y Edición</span></b>");
            lblTitulo.UseMarkup = true;
            vbox.PackStart(lblTitulo, false, false, 5);

            comboOrden = new ComboBoxText();
            comboOrden.AppendText("InOrden");
            comboOrden.AppendText("PreOrden");
            comboOrden.AppendText("PostOrden");
            comboOrden.Active = 0;
            comboOrden.Changed += (s, e) => MostrarRepuestos();

            vbox.PackStart(new Label("Orden de recorrido:"), false, false, 2);
            vbox.PackStart(comboOrden, false, false, 5);

            treeView = new TreeView();
            listStore = new ListStore(typeof(int), typeof(string), typeof(string), typeof(double));
            treeView.Model = listStore;

            treeView.AppendColumn("ID", new CellRendererText(), "text", 0);
            treeView.AppendColumn("Nombre", new CellRendererText(), "text", 1);
            treeView.AppendColumn("Detalles", new CellRendererText(), "text", 2);
            treeView.AppendColumn("Costo", new CellRendererText(), "text", 3);

            ScrolledWindow scroll = new ScrolledWindow();
            scroll.Add(treeView);
            vbox.PackStart(scroll, true, true, 5);

            Button btnEditar = new Button("✏️ Editar Repuesto Seleccionado");
            btnEditar.Clicked += OnEditarClicked;
            vbox.PackStart(btnEditar, false, false, 5);

            Add(vbox);
            MostrarRepuestos();
            ShowAll();
        }

        private void MostrarRepuestos()
        {
            listStore.Clear();
            var recorrido = comboOrden.ActiveText;

            var lista = recorrido switch
            {
                "PreOrden" => sistema.RepuestosAVL.ObtenerPreOrden(),
                "PostOrden" => sistema.RepuestosAVL.ObtenerPostOrden(),
                _ => sistema.RepuestosAVL.ObtenerInOrden()
            };

            foreach (var rep in lista)
            {
                listStore.AppendValues(rep.Id, rep.Nombre, rep.Detalles, rep.Costo);
            }
        }

        private void OnEditarClicked(object? sender, EventArgs e)
        {
            if (treeView.Selection.GetSelected(out TreeIter iter))
            {
                int id = (int)listStore.GetValue(iter, 0);
                NodoAVL? nodo = sistema.RepuestosAVL.BuscarNodoPorId(id);

                if (nodo != null)
                {
                    new EditarRepuestoWindow(nodo, () =>
                    {
                        MostrarRepuestos();
                    });
                }
            }
            else
            {
                MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Warning, ButtonsType.Ok,
                    "Por favor selecciona un repuesto.");
                msg.Run();
                msg.Destroy();
            }
        }
    }
}
