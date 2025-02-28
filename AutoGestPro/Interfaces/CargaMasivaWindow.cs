using Gtk;
using System;

namespace AutoGestPro.Interfaces
{
    public class CargaMasivaWindow : Window
    {
        public CargaMasivaWindow() : base("Menú Carga masiva")
        {
            SetDefaultSize(300, 150);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Hide(); // Podrías usar 'Hide' o 'Destroy' según tu preferencia

            // Contenedor vertical
            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // ComboBox para elegir la entidad
            Label lblEntidad = new Label("Seleccione la entidad:");
            vbox.PackStart(lblEntidad, false, false, 5);

            ComboBoxText comboEntidad = new ComboBoxText();
            comboEntidad.AppendText("Vehiculos");
            comboEntidad.AppendText("Usuarios");
            comboEntidad.AppendText("Repuestos");
            comboEntidad.Active = 0; // Selecciona el primer ítem por defecto
            vbox.PackStart(comboEntidad, false, false, 5);

            // Botón para cargar
            Button btnCargar = new Button("Cargar");
            vbox.PackStart(btnCargar, false, false, 5);

            // Evento al presionar Cargar
            btnCargar.Clicked += (sender, e) =>
            {
                string entidadSeleccionada = comboEntidad.ActiveText;
                Console.WriteLine($"Cargando datos para: {entidadSeleccionada}");
                // Aquí puedes llamar a tu lógica de carga masiva (UserManager, VehicleManager, etc.)
            };

            ShowAll();
        }
    }
}
