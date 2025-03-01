using Gtk;
using System;
using AutoGestPro.Business;
using AutoGestPro.Models;

namespace AutoGestPro.Interfaces
{
    public class IngresoUsuarioWindow : Window
    {
        private MainWindow parent;
        private UserManager userManager;
        
        public IngresoUsuarioWindow(MainWindow parent, UserManager userManager) : base("Ingreso de Usuario")
        {
            this.parent = parent;
            this.userManager = userManager;
            
            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => { parent.Show(); Hide(); };

            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // ID
            Box hboxId = new Box(Orientation.Horizontal, 5);
            Label lblId = new Label("Id:");
            Entry entryId = new Entry();
            hboxId.PackStart(lblId, false, false, 5);
            hboxId.PackStart(entryId, true, true, 5);
            vbox.PackStart(hboxId, false, false, 5);

            // Nombres
            Box hboxNombres = new Box(Orientation.Horizontal, 5);
            Label lblNombres = new Label("Nombres:");
            Entry entryNombres = new Entry();
            hboxNombres.PackStart(lblNombres, false, false, 5);
            hboxNombres.PackStart(entryNombres, true, true, 5);
            vbox.PackStart(hboxNombres, false, false, 5);

            // Apellidos
            Box hboxApellidos = new Box(Orientation.Horizontal, 5);
            Label lblApellidos = new Label("Apellidos:");
            Entry entryApellidos = new Entry();
            hboxApellidos.PackStart(lblApellidos, false, false, 5);
            hboxApellidos.PackStart(entryApellidos, true, true, 5);
            vbox.PackStart(hboxApellidos, false, false, 5);

            // Correo
            Box hboxCorreo = new Box(Orientation.Horizontal, 5);
            Label lblCorreo = new Label("Correo:");
            Entry entryCorreo = new Entry();
            hboxCorreo.PackStart(lblCorreo, false, false, 5);
            hboxCorreo.PackStart(entryCorreo, true, true, 5);
            vbox.PackStart(hboxCorreo, false, false, 5);

            // Contraseña
            Box hboxPass = new Box(Orientation.Horizontal, 5);
            Label lblPass = new Label("Contraseña:");
            Entry entryPass = new Entry();
            entryPass.Visibility = false;
            hboxPass.PackStart(lblPass, false, false, 5);
            hboxPass.PackStart(entryPass, true, true, 5);
            vbox.PackStart(hboxPass, false, false, 5);

            // Botón Guardar
            Button btnGuardar = new Button("Guardar");
            vbox.PackStart(btnGuardar, false, false, 5);
            btnGuardar.Clicked += (sender, e) =>
            {
                try
                {
                    int id = int.Parse(entryId.Text);
                    string nombres = entryNombres.Text;
                    string apellidos = entryApellidos.Text;
                    string correo = entryCorreo.Text;
                    string contrasenia = entryPass.Text;
                    
                    Usuario nuevoUsuario = new Usuario(id, nombres, apellidos, correo, contrasenia);
                    userManager.AddUser(nuevoUsuario);
                    
                    // Imprimir automáticamente en consola todos los usuarios almacenados
                    userManager.ShowUsers();
                    
                    MessageDialog md = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Info,
                        ButtonsType.Ok,
                        "Usuario guardado exitosamente."
                    );
                    md.Run();
                    md.Destroy();

                    // Limpiar los campos para facilitar una nueva entrada
                    entryId.Text = "";
                    entryNombres.Text = "";
                    entryApellidos.Text = "";
                    entryCorreo.Text = "";
                    entryPass.Text = "";
                }
                catch (Exception ex)
                {
                    MessageDialog mdError = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Error,
                        ButtonsType.Ok,
                        "Error al guardar usuario: " + ex.Message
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
