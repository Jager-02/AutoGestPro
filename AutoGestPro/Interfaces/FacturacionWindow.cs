using Gtk;
using System;

namespace AutoGestPro.Interfaces
{
    public class FacturacionWindow : Window
    {
        public FacturacionWindow() : base("Facturación")
        {
            SetDefaultSize(300, 200);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Hide();

            Box vbox = new Box(Orientation.Vertical, 10);
            Add(vbox);

            // ID
            Box hboxId = new Box(Orientation.Horizontal, 5);
            Label lblId = new Label("Id:");
            Entry entryId = new Entry();
            entryId.Sensitive = false; // Deshabilitado (solo lectura)
            hboxId.PackStart(lblId, false, false, 5);
            hboxId.PackStart(entryId, true, true, 5);
            vbox.PackStart(hboxId, false, false, 5);

            // Id_Orden
            Box hboxOrden = new Box(Orientation.Horizontal, 5);

            Label lblOrden = new Label("Id_Orden:");
            Entry entryOrden = new Entry();
            entryOrden.Sensitive = false;
            hboxOrden.PackStart(lblOrden, false, false, 5);
            hboxOrden.PackStart(entryOrden, true, true, 5);
            vbox.PackStart(hboxOrden, false, false, 5);

            // Total
            Box hboxTotal = new Box(Orientation.Horizontal, 5);
            Label lblTotal = new Label("Total:");
            Entry entryTotal = new Entry();
            entryTotal.Sensitive = false;
            hboxTotal.PackStart(lblTotal, false, false, 5);
            hboxTotal.PackStart(entryTotal, true, true, 5);
            vbox.PackStart(hboxTotal, false, false, 5);

            ShowAll();
        }
    }
}
