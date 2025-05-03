using Gtk;
using System;
using System.IO;
using AutoGestPro.Core;
using AutoGestPro.Entidades;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace AutoGestPro.Interfaces
{
    public class CargasMasivasWindow : Window
    {
        private EstructuraDatos sistema;

        public CargasMasivasWindow(EstructuraDatos sistema) : base("Cargas Masivas")
        {
            this.sistema = sistema;
            SetDefaultSize(400, 200);
            SetPosition(WindowPosition.Center);

            VBox vbox = new VBox(false, 10);
            Add(vbox);

            Button btnCargarUsuarios = new Button("Cargar Usuarios (Blockchain)");
            btnCargarUsuarios.Clicked += (s, e) => CargarArchivo("usuarios.json", CargarUsuarios);

            Button btnCargarVehiculos = new Button("Cargar Vehículos");
            btnCargarVehiculos.Clicked += (s, e) => CargarArchivo("vehiculos.json", CargarVehiculos);

            Button btnCargarRepuestos = new Button("Cargar Repuestos");
            btnCargarRepuestos.Clicked += (s, e) => CargarArchivo("repuestos.json", CargarRepuestos);

            vbox.PackStart(btnCargarUsuarios, false, false, 5);
            vbox.PackStart(btnCargarVehiculos, false, false, 5);
            vbox.PackStart(btnCargarRepuestos, false, false, 5);

            ShowAll();
        }

        private void CargarArchivo(string nombre, Action<string> accion)
        {
            FileChooserDialog fileChooser = new FileChooserDialog(
                $"Seleccionar archivo {nombre}", this,
                FileChooserAction.Open, "Cancelar", ResponseType.Cancel, "Cargar", ResponseType.Accept);

            if (fileChooser.Run() == (int)ResponseType.Accept)
            {
                string ruta = fileChooser.Filename;
                fileChooser.Destroy();
                try
                {
                    string contenido = File.ReadAllText(ruta);
                    accion(contenido);
                    MostrarMensaje($"✅ {nombre} cargado correctamente.");
                }
                catch (Exception ex)
                {
                    MostrarMensaje($"❌ Error al cargar archivo: {ex.Message}");
                }
            }
            else
            {
                fileChooser.Destroy();
            }
        }

        private void CargarUsuarios(string contenido)
        {
            var usuarios = JsonConvert.DeserializeObject<List<Usuario>>(contenido);
            if (usuarios != null)
            {
                foreach (var usuario in usuarios)
                {
                    sistema.Usuarios.InsertarUsuario(usuario);
                }
            }
        }

        private void CargarVehiculos(string contenido)
        {
            var vehiculos = JsonConvert.DeserializeObject<List<Vehiculo>>(contenido);
            if (vehiculos != null)
            {
                foreach (var vehiculo in vehiculos)
                {
                    sistema.Vehiculos.InsertarFinal(vehiculo);
                }
            }
        }

        private void CargarRepuestos(string contenido)
        {
            var repuestos = JsonConvert.DeserializeObject<List<Repuesto>>(contenido);
            if (repuestos != null)
            {
                foreach (var repuesto in repuestos)
                {
                    sistema.RepuestosAVL.Insertar(repuesto);
                }
            }
        }

        private void MostrarMensaje(string mensaje)
        {
            MessageDialog msg = new MessageDialog(this,
                DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, mensaje);
            msg.Run();
            msg.Destroy();
        }
    }
}
