using Gtk;
using System;
using AutoGestPro.Core;
using AutoGestPro.Entidades;

namespace AutoGestPro.Interfaces
{
    public class UsuariosTablaWindow : Window
    {
        private TreeView treeView;
        private ListStore listStore;

        public UsuariosTablaWindow(EstructuraDatos sistema) : base("Usuarios")
        {
            SetDefaultSize(600, 400);
            SetPosition(WindowPosition.Center);

            VBox vbox = new VBox(false, 10);
            Add(vbox);

            treeView = new TreeView();
            ScrolledWindow scroll = new ScrolledWindow();
            scroll.Add(treeView);
            vbox.PackStart(scroll, true, true, 5);

            // Definir columnas
            treeView.AppendColumn("ID", new CellRendererText(), "text", 0);
            treeView.AppendColumn("Nombre", new CellRendererText(), "text", 1);
            treeView.AppendColumn("Correo", new CellRendererText(), "text", 2);
            treeView.AppendColumn("Edad", new CellRendererText(), "text", 3);
            treeView.AppendColumn("Contraseña (SHA-256)", new CellRendererText(), "text", 4);

            listStore = new ListStore(typeof(string), typeof(string), typeof(string), typeof(int), typeof(string));
            treeView.Model = listStore;

            // Cargar datos desde Blockchain
            foreach (Usuario usuario in sistema.Usuarios.ObtenerUsuarios())
            {
                listStore.AppendValues(
                    usuario.Id.ToString(),
                    $"{usuario.Nombres} {usuario.Apellidos}",
                    usuario.Correo,
                    usuario.Edad,
                    usuario.Contrasenia
                );
            }

            Label lblInfo = new Label("⚠️ La edición de usuarios está deshabilitada por integridad de la Blockchain.");
            vbox.PackStart(lblInfo, false, false, 5);

            ShowAll();
        }
    }
}
