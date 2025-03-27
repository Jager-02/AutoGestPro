using Gtk;
using System;
using AutoGestPro.Entidades;
using AutoGestPro.Estructuras.ArbolAVL;

namespace AutoGestPro.Interfaces
{
    public class EditarRepuestoWindow : Window
    {
        private NodoAVL nodo;
        private Entry entryNombre;
        private Entry entryDetalles;
        private SpinButton spinCosto;
        private System.Action onUpdateCallback;

        public EditarRepuestoWindow(NodoAVL nodo, System.Action onUpdateCallback) : base("Editar Repuesto")
        {
            this.nodo = nodo;
            this.onUpdateCallback = onUpdateCallback;

            SetDefaultSize(400, 250);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            entryNombre = new Entry(nodo.Valor.Nombre);
            entryDetalles = new Entry(nodo.Valor.Detalles);
            spinCosto = new SpinButton(0, 100000, 0.01) { Value = nodo.Valor.Costo };

            vbox.PackStart(new Label("Nombre:"), false, false, 2);
            vbox.PackStart(entryNombre, false, false, 2);
            vbox.PackStart(new Label("Detalles:"), false, false, 2);
            vbox.PackStart(entryDetalles, false, false, 2);
            vbox.PackStart(new Label("Costo:"), false, false, 2);
            vbox.PackStart(spinCosto, false, false, 2);

            Button btnGuardar = new Button("💾 Guardar Cambios");
            btnGuardar.Clicked += OnGuardarClicked;
            vbox.PackStart(btnGuardar, false, false, 10);

            Add(vbox);
            ShowAll();
        }

        private void OnGuardarClicked(object? sender, EventArgs e)
        {
            nodo.Valor.Nombre = entryNombre.Text.Trim();
            nodo.Valor.Detalles = entryDetalles.Text.Trim();
            nodo.Valor.Costo = spinCosto.Value;

            MessageDialog msg = new MessageDialog(this,
                DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                "✅ Repuesto actualizado correctamente.");
            msg.Run();
            msg.Destroy();

            onUpdateCallback?.Invoke();
            Destroy();
        }
    }
}
