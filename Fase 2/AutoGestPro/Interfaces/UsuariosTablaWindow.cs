using Gtk;
using System;
using AutoGestPro.Entidades;
using AutoGestPro.Core;
using AutoGestPro.Estructuras.ListaSimple;

namespace AutoGestPro.Interfaces
{
    public class UsuariosTablaWindow : Window
    {
        private EstructuraDatos sistema;
        private TreeView treeView;
        private ListStore listStore;

        public UsuariosTablaWindow(EstructuraDatos sistema) : base("Usuarios Registrados")
        {
            this.sistema = sistema;
            SetDefaultSize(600, 400);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            // Crear TreeView con columnas
            treeView = new TreeView();
            listStore = new ListStore(typeof(string), typeof(string), typeof(string), typeof(int), typeof(string));
            treeView.Model = listStore;

            treeView.AppendColumn("ID", new CellRendererText(), "text", 0);
            treeView.AppendColumn("Nombre", new CellRendererText(), "text", 1);
            treeView.AppendColumn("Correo", new CellRendererText(), "text", 2);
            treeView.AppendColumn("Edad", new CellRendererText(), "text", 3);
            treeView.AppendColumn("Contraseña", new CellRendererText(), "text", 4);

            ScrolledWindow scroll = new ScrolledWindow();
            scroll.Add(treeView);
            vbox.PackStart(scroll, true, true, 5);

            Button btnEditar = new Button("✏️ Editar Usuario Seleccionado");
            btnEditar.Clicked += OnEditarClicked;
            vbox.PackStart(btnEditar, false, false, 5);

            Add(vbox);
            MostrarUsuarios();
            ShowAll();
        }

        private void MostrarUsuarios()
        {
            listStore.Clear();
            sistema.Usuarios.Recorrer(usuario =>
            {
                listStore.AppendValues(
                    usuario.Id.ToString(),
                    $"{usuario.Nombres} {usuario.Apellidos}",
                    usuario.Correo,
                    usuario.Edad,
                    usuario.Contrasenia
                );
            });
        }

        private void OnEditarClicked(object sender, EventArgs e)
        {
            if (treeView.Selection.GetSelected(out TreeIter iter))
            {
                string idStr = (string)listStore.GetValue(iter, 0);
                int id = int.Parse(idStr);

                Usuario? seleccionado = sistema.Usuarios.Buscar(u => u.Id == id);

                if (seleccionado != null)
                {
                    new EditarUsuarioWindow(seleccionado, () =>
                    {
                        MostrarUsuarios(); // Actualizar tabla tras edición
                    });
                }
            }
            else
            {
                MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Warning, ButtonsType.Ok,
                    "Por favor selecciona un usuario.");
                msg.Run();
                msg.Destroy();
            }
        }
    }
}
