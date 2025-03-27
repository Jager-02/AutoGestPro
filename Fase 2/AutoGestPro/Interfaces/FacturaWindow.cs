using Gtk;
using AutoGestPro.Entidades;
using System.Collections.Generic;

namespace AutoGestPro.Interfaces
{
    public class FacturaWindow : Window
    {
        public FacturaWindow(Factura factura, List<Repuesto> repuestos) : base("Factura Generada")
        {
            SetDefaultSize(400, 300);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            Label lblTitulo = new Label("<b><span size='large'>🧾 Factura</span></b>");
            lblTitulo.UseMarkup = true;
            vbox.PackStart(lblTitulo, false, false, 5);

            vbox.PackStart(new Label($"🧾 ID Factura: {factura.Id}"), false, false, 2);
            vbox.PackStart(new Label($"🔧 ID Servicio: {factura.IdServicio}"), false, false, 2);

            Frame frame = new Frame("📦 Repuestos incluidos");
            VBox repuestosBox = new VBox { Spacing = 3 };

            foreach (var rep in repuestos)
            {
                repuestosBox.PackStart(new Label($"• {rep.Nombre} - Q{rep.Costo:0.00}"), false, false, 1);
            }

            frame.Add(repuestosBox);
            vbox.PackStart(frame, false, false, 5);

            vbox.PackStart(new Label($"💰 Total a pagar: Q{factura.Total:0.00}"), false, false, 5);

            Button btnCerrar = new Button("Cerrar");
            btnCerrar.Clicked += (s, e) => Destroy();
            vbox.PackStart(btnCerrar, false, false, 10);

            Add(vbox);
            ShowAll();
        }
    }
}
