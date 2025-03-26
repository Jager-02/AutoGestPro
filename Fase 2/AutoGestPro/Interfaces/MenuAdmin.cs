using Gtk;
using System;
using AutoGestPro.Core;
using AutoGestPro.Entidades;

namespace AutoGestPro.Interfaces
{
    public unsafe class MenuAdmin : Window
    {
        private EstructuraDatos sistema;

        public MenuAdmin(EstructuraDatos sistema) : base("Panel de Administración - AutoGest Pro")
        {
            this.sistema = sistema;

            SetDefaultSize(400, 600);
            SetPosition(WindowPosition.Center);
            DeleteEvent += delegate { Application.Quit(); };

            VBox vbox = new VBox { Spacing = 12 };

            Label lblTitulo = new Label("<span size='x-large'><b>Panel Principal del Administrador</b></span>");
            lblTitulo.UseMarkup = true;
            vbox.PackStart(lblTitulo, false, false, 10);

            // Botones principales
            Button btnCargas = new Button("📥 Cargas Masivas");
            btnCargas.Clicked += (s, e) =>
            {
                new CargasMasivasWindow(sistema);
            };

            Button btnGestion = new Button("🧑‍💼 Gestión de Entidades");
            btnGestion.Clicked += (s, e) =>
            {
                new GestionEntidadesWindow(sistema);
            };

            Button btnRepuestos = new Button("🛠️ Actualización de Repuestos");
            btnRepuestos.Clicked += (s, e) =>
            {
                MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                    "👉 Aquí se podrá actualizar información de repuestos.");
                msg.Run();
                msg.Destroy();

                // new RepuestosWindow(sistema);
            };

            Button btnVisualizar = new Button("🔍 Visualización de Repuestos");
            btnVisualizar.Clicked += (s, e) =>
            {
                sistema.RepuestosAVL.RecorridoInOrden();
                MostrarMensaje("🧩 Repuestos impresos en consola (InOrden)");
            };

            Button btnServicio = new Button("⚙️ Generar Servicios");
            btnServicio.Clicked += (s, e) =>
            {
                MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                    "👉 Aquí se creará un servicio y su factura.");
                msg.Run();
                msg.Destroy();

                // new ServiciosWindow(sistema);
            };

            Button btnLogs = new Button("📋 Control de Logueo");
            btnLogs.Clicked += (s, e) =>
            {
                MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                    "👉 Aquí se mostrará y exportará el log de accesos.");
                msg.Run();
                msg.Destroy();

                // new LogsWindow(sistema);
            };

            Button btnReportes = new Button("📊 Generar Reportes");
            btnReportes.Clicked += (s, e) =>
            {
                MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                    "👉 Aquí se generarán archivos .dot y reportes JSON.");
                msg.Run();
                msg.Destroy();

                // new ReportesWindow(sistema);
            };

            Button btnSalir = new Button("🚪 Salir");
            btnSalir.Clicked += (s, e) => Application.Quit();

            // Agregar todos los botones al VBox
            foreach (var btn in new[] {
                btnCargas, btnGestion, btnRepuestos, btnVisualizar,
                btnServicio, btnLogs, btnReportes, btnSalir
            })
            {
                vbox.PackStart(btn, false, false, 5);
            }

            Add(vbox);
            ShowAll();
        }

        private void MostrarMensaje(string texto)
        {
            MessageDialog msg = new MessageDialog(this,
                DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, texto);
            msg.Run();
            msg.Destroy();
        }
    }
}