using Gtk;
using System;
using ListaNode = AutoGestPro.Estructuras.ListaDoblementeEnlazada.Node;

namespace AutoGestPro.Interfaces
{
    public unsafe class EditarVehiculoWindow : Window
    {
        private ListaNode* nodo;
        private SpinButton spinIdUsuario;
        private Entry entryMarca;
        private SpinButton spinModelo;
        private Entry entryPlaca;
        private System.Action onUpdateCallback;

        public EditarVehiculoWindow(ListaNode* nodo, System.Action onUpdateCallback) : base("Editar Vehículo")
        {
            this.nodo = nodo;
            this.onUpdateCallback = onUpdateCallback;

            SetDefaultSize(400, 250);
            SetPosition(WindowPosition.Center);
            DeleteEvent += (o, args) => Destroy();

            VBox vbox = new VBox { Spacing = 10 };

            spinIdUsuario = new SpinButton(0, 9999, 1) { Value = nodo->Id_Usuario };

            entryMarca = new Entry(new string(nodo->Marca).TrimEnd('\0'));

            string modeloStr = new string(nodo->Modelo).TrimEnd('\0');
            int modeloVal = int.TryParse(modeloStr, out int m) ? m : 0;
            spinModelo = new SpinButton(1900, 2100, 1) { Value = modeloVal };

            entryPlaca = new Entry(new string(nodo->Placa).TrimEnd('\0'));

            vbox.PackStart(new Label("ID Usuario:"), false, false, 2);
            vbox.PackStart(spinIdUsuario, false, false, 2);
            vbox.PackStart(new Label("Marca:"), false, false, 2);
            vbox.PackStart(entryMarca, false, false, 2);
            vbox.PackStart(new Label("Modelo:"), false, false, 2);
            vbox.PackStart(spinModelo, false, false, 2);
            vbox.PackStart(new Label("Placa:"), false, false, 2);
            vbox.PackStart(entryPlaca, false, false, 2);

            Button btnGuardar = new Button("💾 Guardar Cambios");
            btnGuardar.Clicked += OnGuardarClicked;
            vbox.PackStart(btnGuardar, false, false, 10);

            Add(vbox);
            ShowAll();
        }

        private void OnGuardarClicked(object? sender, EventArgs e)
        {
            nodo->Id_Usuario = (int)spinIdUsuario.Value;

            // Marca
            string nuevaMarca = entryMarca.Text.PadRight(20, '\0');
            for (int i = 0; i < 20; i++) nodo->Marca[i] = i < nuevaMarca.Length ? nuevaMarca[i] : '\0';

            // Modelo
            string nuevoModelo = ((int)spinModelo.Value).ToString().PadRight(5, '\0');
            for (int i = 0; i < 5; i++) nodo->Modelo[i] = i < nuevoModelo.Length ? nuevoModelo[i] : '\0';

            // Placa
            string nuevaPlaca = entryPlaca.Text.PadRight(10, '\0');
            for (int i = 0; i < 10; i++) nodo->Placa[i] = i < nuevaPlaca.Length ? nuevaPlaca[i] : '\0';

            MessageDialog msg = new MessageDialog(this,
                DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
                "✅ Vehículo actualizado correctamente.");
            msg.Run();
            msg.Destroy();

            onUpdateCallback?.Invoke();
            Destroy();
        }
    }
}
