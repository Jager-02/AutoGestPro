using Gtk;
using System;
using AutoGestPro.Business;

namespace AutoGestPro.Interfaces
{
    public class EditarUsuarioWindow : Window
    {
        private MainWindow parent;
        private UserManager userManager;
        
        public EditarUsuarioWindow(MainWindow parent, UserManager userManager) : base("Editar Usuario")
        {
            this.parent = parent;
            this.userManager = userManager;
            
            SetDefaultSize(400, 350);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => { parent.Show(); Hide(); };

            // Contenedor principal
            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // Panel de búsqueda por ID
            Box hboxId = new Box(Orientation.Horizontal, 5);
            Label lblId = new Label("Id:");
            Entry entryId = new Entry();
            Button btnBuscar = new Button("Buscar");
            hboxId.PackStart(lblId, false, false, 5);
            hboxId.PackStart(entryId, true, true, 5);
            hboxId.PackStart(btnBuscar, false, false, 5);
            vbox.PackStart(hboxId, false, false, 5);

            // Campos para mostrar y editar la información
            Box hboxNombres = new Box(Orientation.Horizontal, 5);
            Label lblNombres = new Label("Nombres:");
            Entry entryNombres = new Entry();
            hboxNombres.PackStart(lblNombres, false, false, 5);
            hboxNombres.PackStart(entryNombres, true, true, 5);
            vbox.PackStart(hboxNombres, false, false, 5);

            Box hboxApellidos = new Box(Orientation.Horizontal, 5);
            Label lblApellidos = new Label("Apellidos:");
            Entry entryApellidos = new Entry();
            hboxApellidos.PackStart(lblApellidos, false, false, 5);
            hboxApellidos.PackStart(entryApellidos, true, true, 5);
            vbox.PackStart(hboxApellidos, false, false, 5);

            Box hboxCorreo = new Box(Orientation.Horizontal, 5);
            Label lblCorreo = new Label("Correo:");
            Entry entryCorreo = new Entry();
            hboxCorreo.PackStart(lblCorreo, false, false, 5);
            hboxCorreo.PackStart(entryCorreo, true, true, 5);
            vbox.PackStart(hboxCorreo, false, false, 5);

            Box hboxPass = new Box(Orientation.Horizontal, 5);
            Label lblPass = new Label("Contraseña:");
            Entry entryPass = new Entry();
            entryPass.Visibility = false;
            hboxPass.PackStart(lblPass, false, false, 5);
            hboxPass.PackStart(entryPass, true, true, 5);
            vbox.PackStart(hboxPass, false, false, 5);

            // Botón Actualizar
            Button btnActualizar = new Button("Actualizar");
            vbox.PackStart(btnActualizar, false, false, 5);

            // Botón Eliminar
            Button btnEliminar = new Button("Eliminar");
            vbox.PackStart(btnEliminar, false, false, 5);

            // Botón Regresar
            Button btnRegresar = new Button("Regresar");
            vbox.PackStart(btnRegresar, false, false, 5);

            // Lógica para el botón Buscar
            btnBuscar.Clicked += (sender, e) =>
            {
                if (!int.TryParse(entryId.Text, out int id))
                {
                    MessageDialog mdError = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "ID inválido."
                    );
                    mdError.Run();
                    mdError.Destroy();
                    return;
                }
                Console.WriteLine($"Buscando usuario con ID: {id}");
                var usuario = userManager.BuscarUsuario(id);
                if (usuario == null)
                {
                    MessageDialog md = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "Usuario no encontrado."
                    );
                    md.Run();
                    md.Destroy();
                }
                else
                {
                    entryNombres.Text = usuario.Nombres;
                    entryApellidos.Text = usuario.Apellidos;
                    entryCorreo.Text = usuario.Correo;
                    entryPass.Text = usuario.contrsenia;
                }
            };

            // Lógica para el botón Actualizar
            btnActualizar.Clicked += (sender, e) =>
            {
                if (!int.TryParse(entryId.Text, out int id))
                {
                    MessageDialog mdError = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "ID inválido."
                    );
                    mdError.Run();
                    mdError.Destroy();
                    return;
                }
                var usuario = userManager.BuscarUsuario(id);
                if (usuario == null)
                {
                    MessageDialog md = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "Usuario no encontrado. No se puede actualizar."
                    );
                    md.Run();
                    md.Destroy();
                }
                else
                {
                    usuario.Nombres = entryNombres.Text;
                    usuario.Apellidos = entryApellidos.Text;
                    usuario.Correo = entryCorreo.Text;
                    usuario.contrsenia = entryPass.Text;

                    MessageDialog md = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Info,
                        ButtonsType.Ok,
                        "Usuario actualizado correctamente."
                    );
                    md.Run();
                    md.Destroy();
                }
            };

            // Lógica para el botón Eliminar
            btnEliminar.Clicked += (sender, e) =>
            {
                if (!int.TryParse(entryId.Text, out int id))
                {
                    MessageDialog mdError = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "ID inválido."
                    );
                    mdError.Run();
                    mdError.Destroy();
                    return;
                }
                var usuario = userManager.BuscarUsuario(id);
                if (usuario == null)
                {
                    MessageDialog md = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "Usuario no encontrado. No se puede eliminar."
                    );
                    md.Run();
                    md.Destroy();
                }
                else
                {
                    // Confirmar eliminación
                    MessageDialog confirm = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Question,
                        ButtonsType.YesNo,
                        "¿Está seguro de eliminar este usuario?"
                    );
                    ResponseType respuesta = (ResponseType)confirm.Run();
                    confirm.Destroy();
                    if (respuesta == ResponseType.Yes)
                    {
                        userManager.RemoveUser(usuario);
                        MessageDialog md = new MessageDialog(
                            this,
                            DialogFlags.Modal,
                            MessageType.Info,
                            ButtonsType.Ok,
                            "Usuario eliminado correctamente."
                        );
                        md.Run();
                        md.Destroy();

                        // Limpiar los campos
                        entryId.Text = "";
                        entryNombres.Text = "";
                        entryApellidos.Text = "";
                        entryCorreo.Text = "";
                        entryPass.Text = "";
                    }
                }
            };

            // Lógica para el botón Regresar
            btnRegresar.Clicked += (sender, e) =>
            {
                parent.Show();
                Hide();
            };

            ShowAll();
        }
    }
}
