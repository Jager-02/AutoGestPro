using Gtk;
using System;
using AutoGestPro.Business;
using AutoGestPro.Models;

namespace AutoGestPro.Interfaces
{
    public class FacturacionWindow : Window
    {
        private MainWindow parent;
        private FacturaManager facturaManager;
        
        public FacturacionWindow(MainWindow parent, FacturaManager facturaManager) : base("Facturación")
        {
            this.parent = parent;
            this.facturaManager = facturaManager;
            
            SetDefaultSize(300, 250);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => { parent.Show(); Hide(); };

            // Contenedor principal
            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // Panel para mostrar la factura cancelada
            Box hboxId = new Box(Orientation.Horizontal, 5);
            Label lblId = new Label("Id:");
            Entry entryId = new Entry { Sensitive = false };
            hboxId.PackStart(lblId, false, false, 5);
            hboxId.PackStart(entryId, true, true, 5);
            vbox.PackStart(hboxId, false, false, 5);

            Box hboxOrden = new Box(Orientation.Horizontal, 5);
            Label lblOrden = new Label("Id Orden:");
            Entry entryOrden = new Entry { Sensitive = false };
            hboxOrden.PackStart(lblOrden, false, false, 5);
            hboxOrden.PackStart(entryOrden, true, true, 5);
            vbox.PackStart(hboxOrden, false, false, 5);

            Box hboxTotal = new Box(Orientation.Horizontal, 5);
            Label lblTotal = new Label("Total:");
            Entry entryTotal = new Entry { Sensitive = false };
            hboxTotal.PackStart(lblTotal, false, false, 5);
            hboxTotal.PackStart(entryTotal, true, true, 5);
            vbox.PackStart(hboxTotal, false, false, 5);

            // Botón para cancelar la factura
            Button btnCancelar = new Button("Cancelar Factura");
            vbox.PackStart(btnCancelar, false, false, 5);

            // Botón Regresar
            Button btnRegresar = new Button("Regresar");
            vbox.PackStart(btnRegresar, false, false, 5);

            // Evento del botón Cancelar Factura
            btnCancelar.Clicked += (sender, e) =>
            {
                Factura? facturaCancelada = facturaManager.CancelarFactura();
                if (facturaCancelada != null)
                {
                    entryId.Text = facturaCancelada.ID.ToString();
                    entryOrden.Text = facturaCancelada.ID_Orden.ToString();
                    entryTotal.Text = facturaCancelada.Total.ToString("F2");
                }
                else
                {
                    MessageDialog md = new MessageDialog(
                        this,
                        DialogFlags.Modal,
                        MessageType.Info,
                        ButtonsType.Ok,
                        "No hay facturas para cancelar."
                    );
                    md.Run();
                    md.Destroy();
                }
            };

            // Evento del botón Regresar
            btnRegresar.Clicked += (sender, e) =>
            {
                parent.Show();
                Hide();
            };

            ShowAll();
        }
    }
}
