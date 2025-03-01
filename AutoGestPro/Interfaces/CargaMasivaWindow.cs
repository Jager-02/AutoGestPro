using Gtk;
using System;
using AutoGestPro.Business;

namespace AutoGestPro.Interfaces
{
    public class CargaMasivaWindow : Window
    {
        private MainWindow parent;
        private UserManager userManager;
        private VehicleManager vehicleManager;
        private RepuestoManager repuestoManager;
        
        public CargaMasivaWindow(MainWindow parent, UserManager userManager, VehicleManager vehicleManager, RepuestoManager repuestoManager)
            : base("Menú Carga Masiva")
        {
            this.parent = parent;
            this.userManager = userManager;
            this.vehicleManager = vehicleManager;
            this.repuestoManager = repuestoManager;
            
            SetDefaultSize(300, 180);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => { parent.Show(); Hide(); };

            // Contenedor principal
            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // Etiqueta y ComboBox para elegir la entidad
            Label lblEntidad = new Label("Seleccione la entidad:");
            vbox.PackStart(lblEntidad, false, false, 5);

            ComboBoxText comboEntidad = new ComboBoxText();
            comboEntidad.AppendText("Vehiculos");
            comboEntidad.AppendText("Usuarios");
            comboEntidad.AppendText("Repuestos");
            comboEntidad.Active = 0;
            vbox.PackStart(comboEntidad, false, false, 5);

            // Botón para examinar el archivo
            Button btnExaminar = new Button("Examinar Archivo");
            vbox.PackStart(btnExaminar, false, false, 5);

            // Etiqueta para mostrar la ruta del archivo seleccionado
            Label lblRuta = new Label("Archivo no seleccionado");
            vbox.PackStart(lblRuta, false, false, 5);

            btnExaminar.Clicked += (sender, e) =>
            {
                FileChooserDialog fileChooser = new FileChooserDialog(
                    "Seleccione un archivo",
                    this,
                    FileChooserAction.Open,
                    "Cancelar", ResponseType.Cancel,
                    "Seleccionar", ResponseType.Accept);

                if (fileChooser.Run() == (int)ResponseType.Accept)
                {
                    string rutaArchivo = fileChooser.Filename;
                    lblRuta.Text = rutaArchivo;
                }
                fileChooser.Destroy();
            };

            // Botón para iniciar la carga masiva
            Button btnCargar = new Button("Cargar");
            vbox.PackStart(btnCargar, false, false, 5);
            btnCargar.Clicked += (sender, e) =>
            {
                string entidadSeleccionada = comboEntidad.ActiveText;
                string ruta = lblRuta.Text;
                if (ruta.Equals("Archivo no seleccionado"))
                {
                    MessageDialog md = new MessageDialog(this,
                        DialogFlags.Modal, MessageType.Error,
                        ButtonsType.Ok, "Debe seleccionar un archivo.");
                    md.Run();
                    md.Destroy();
                    return;
                }
                Console.WriteLine($"Cargando datos para: {entidadSeleccionada} desde {ruta}");
                switch (entidadSeleccionada)
                {
                    case "Usuarios":
                        userManager.LoadUsersFromJSON(ruta);
                        break;
                    case "Vehiculos":
                        vehicleManager.LoadVehiclesFromJSON(ruta);
                        break;
                    case "Repuestos":
                        repuestoManager.LoadRepuestosFromJSON(ruta);
                        break;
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
