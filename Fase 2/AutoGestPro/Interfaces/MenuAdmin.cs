using Gtk;
using System;
using AutoGestPro.Core;
using AutoGestPro.Entidades;
using AutoGestPro.Entidades;
using AutoGestPro.Reportes;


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
            DeleteEvent += (o, args) =>
            {
                var sesion = sistema.Sesiones.LastOrDefault(s => s.Usuario == sistema.UsuarioActual && s.Salida == null);
                if (sesion != null)
                    sesion.CerrarSesion();

                new LoginWindow(sistema);
                Destroy();
            };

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

            Button btnVisualizarRepuestos = new Button("🧾 Visualización de Repuestos");
            btnVisualizarRepuestos.Clicked += (s, e) =>
            {
                new RepuestosTablaWindow(sistema);
            };

            Button btnServicio = new Button("⚙️ Generar Servicios");
            btnServicio.Clicked += (s, e) =>
            {
                new GenerarServicioWindow(sistema);
            };

            Button btnVerFacturas = new Button("📑 Ver Facturas");
            btnVerFacturas.Clicked += (s, e) =>
            {
                new FacturasTablaWindow(sistema);
            };
            
            Button btnLogs = new Button("📋 Control de Logueo");
            btnLogs.Clicked += (s, e) =>
            {
                new ControlLogueoWindow(sistema);
            };

            Button btnReportes = new Button("📊 Generar Reportes");
            btnReportes.Clicked += (s, e) =>
            {
                try
                {
                    GenerarReporteUsuarios.Generar(sistema);
                    GenerarReporteVehiculos.Generar(sistema);
                    GenerarReporteRepuestos.Generar(sistema.RepuestosAVL);
                    GenerarReporteServicios.Generar(sistema.Servicios);
                    GenerarReporteFacturas.Generar(sistema.Facturas);

                    MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                        "✅ Los reportes visuales de usuarios y vehículos fueron generados correctamente en la carpeta /Reportes.");
                    msg.Run();
                    msg.Destroy();
                }
                catch (Exception ex)
                {
                    MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok,
                        $"❌ Error al generar los reportes: {ex.Message}");
                    msg.Run();
                    msg.Destroy();
                }
            };

            Button btnSalir = new Button("🚪 Salir");
            btnSalir.Clicked += (s, e) =>
            {
                var sesion = sistema.Sesiones.LastOrDefault(s => s.Usuario == sistema.UsuarioActual && s.Salida == null);
                if (sesion != null)
                    sesion.CerrarSesion();

                new LoginWindow(sistema);
                Destroy(); // Cierra la ventana actual
            };

            // Agregar todos los botones al VBox
            foreach (var btn in new[] {
                btnCargas, btnGestion, btnVisualizarRepuestos,
                btnServicio, btnVerFacturas,btnLogs, btnReportes, btnSalir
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