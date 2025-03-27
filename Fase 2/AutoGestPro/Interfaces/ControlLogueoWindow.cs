using Gtk;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AutoGestPro.Core;
using AutoGestPro.Entidades;

namespace AutoGestPro.Interfaces
{
    public class ControlLogueoWindow : Window
    {
        private EstructuraDatos sistema;
        private TreeView tree;
        private ListStore store;

        public ControlLogueoWindow(EstructuraDatos sistema) : base("Control de Logueo")
        {
            this.sistema = sistema;

            SetDefaultSize(500, 400);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            Label lblTitulo = new Label("<b><span size='large'>🧑‍💼 Control de Logueo</span></b>");
            lblTitulo.UseMarkup = true;
            vbox.PackStart(lblTitulo, false, false, 5);

            store = new ListStore(typeof(string), typeof(string), typeof(string));
            tree = new TreeView(store);
            tree.AppendColumn("Usuario", new CellRendererText(), "text", 0);
            tree.AppendColumn("Entrada", new CellRendererText(), "text", 1);
            tree.AppendColumn("Salida", new CellRendererText(), "text", 2);

            ScrolledWindow scroll = new ScrolledWindow();
            scroll.Add(tree);
            vbox.PackStart(scroll, true, true, 5);

            Button btnExportar = new Button("💾 Exportar a JSON");
            btnExportar.Clicked += OnExportar;
            vbox.PackStart(btnExportar, false, false, 5);

            Add(vbox);
            CargarSesiones();
            ShowAll();
        }

        private void CargarSesiones()
        {
            store.Clear();
            foreach (var sesion in sistema.Sesiones)
            {
                string entrada = sesion.Entrada.ToString("yyyy-MM-dd HH:mm:ss.ff");
                string salida = sesion.Salida?.ToString("yyyy-MM-dd HH:mm:ss.ff") ?? "(activa)";
                store.AppendValues(sesion.Usuario, entrada, salida);
            }
        }

        private void OnExportar(object? sender, EventArgs e)
        {
            try
            {
                var sesionesExportar = new List<object>();
                foreach (var sesion in sistema.Sesiones)
                {
                    if (sesion.Salida != null)
                    {
                        sesionesExportar.Add(new
                        {
                            usuario = sesion.Usuario,
                            entrada = sesion.Entrada.ToString("yyyy-MM-dd HH:mm:ss.ff"),
                            salida = sesion.Salida?.ToString("yyyy-MM-dd HH:mm:ss.ff")
                        });
                    }
                }

                // Usar ruta segura con System.IO
                string folderPath = "JSON";
                string fullPath = System.IO.Path.Combine(folderPath, "sesiones_logueo.json");
                System.IO.Directory.CreateDirectory(folderPath); // Asegura que la carpeta exista

                string json = System.Text.Json.JsonSerializer.Serialize(
                    sesionesExportar,
                    new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

                System.IO.File.WriteAllText(fullPath, json);

                MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                    $"✅ Archivo JSON exportado correctamente en:\n{fullPath}");
                msg.Run();
                msg.Destroy();
            }
            catch (Exception ex)
            {
                MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok,
                    $"Error al exportar JSON:\n{ex.Message}");
                msg.Run();
                msg.Destroy();
            }
        }
    }
}
