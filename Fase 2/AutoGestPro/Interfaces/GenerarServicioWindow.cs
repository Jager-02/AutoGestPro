using Gtk;
using System;
using System.Linq;
using System.Collections.Generic;
using AutoGestPro.Entidades;
using AutoGestPro.Core;

namespace AutoGestPro.Interfaces
{
public class GenerarServicioWindow : Window
{
    private EstructuraDatos sistema;

    private ComboBoxText comboUsuarios;
    private ComboBoxText comboVehiculos;
    private VBox repuestosBox;
    private TextView txtDetalles;
    private Label lblCosto;
    private Entry entryIdServicio;
    private Button btnGenerar;

    private Dictionary<int, CheckButton> checkRepuestos = new();

    public GenerarServicioWindow(EstructuraDatos sistema) : base("Generar Servicio")
    {
        this.sistema = sistema;

        SetDefaultSize(600, 500);
        SetPosition(WindowPosition.Center);
        DeleteEvent += (o, args) => Destroy();

        VBox vbox = new VBox { Spacing = 10 };

        Label titulo = new Label("<b><span size='large'>📄 Generación de Servicio</span></b>");
        titulo.UseMarkup = true;
        vbox.PackStart(titulo, false, false, 5);

        // Campo para ingresar ID del servicio
        vbox.PackStart(new Label("🆔 Ingresar ID del Servicio:"), false, false, 2);
        entryIdServicio = new Entry();
        vbox.PackStart(entryIdServicio, false, false, 2);

        comboUsuarios = new ComboBoxText();
        foreach (var u in sistema.Usuarios.ObtenerTodos())
            comboUsuarios.AppendText($"{u.Id} - {u.Nombres} {u.Apellidos}");
        comboUsuarios.Changed += OnUsuarioChanged;
        vbox.PackStart(new Label("👤 Selecciona un Usuario:"), false, false, 2);
        vbox.PackStart(comboUsuarios, false, false, 2);

        comboVehiculos = new ComboBoxText();
        vbox.PackStart(new Label("🚗 Selecciona un Vehículo:"), false, false, 2);
        vbox.PackStart(comboVehiculos, false, false, 2);

        vbox.PackStart(new Label("🧰 Repuestos utilizados:"), false, false, 2);
        ScrolledWindow scroll = new ScrolledWindow();
        repuestosBox = new VBox { Spacing = 5 };
        scroll.AddWithViewport(repuestosBox);
        scroll.SetSizeRequest(400, 100);
        vbox.PackStart(scroll, false, false, 5);

        vbox.PackStart(new Label("📝 Detalles del Servicio:"), false, false, 2);
        txtDetalles = new TextView();
        txtDetalles.WrapMode = WrapMode.Word;
        txtDetalles.SetSizeRequest(400, 60);
        vbox.PackStart(txtDetalles, false, false, 5);

        lblCosto = new Label("💲 Costo Total: Q0.00");
        vbox.PackStart(lblCosto, false, false, 5);

        btnGenerar = new Button("💾 Generar Servicio");
        btnGenerar.Clicked += OnGenerarServicio;
        vbox.PackStart(btnGenerar, false, false, 10);

        Add(vbox);
        MostrarRepuestos();
        ShowAll();
    }

    private void OnUsuarioChanged(object? sender, EventArgs e)
    {
        comboVehiculos.RemoveAll();

        if (comboUsuarios.ActiveText == null) return;

        int idUsuario = int.Parse(comboUsuarios.ActiveText.Split(" - ")[0]);

        unsafe
        {
            var nodo = sistema.Vehiculos.ObtenerCabeza();
            while (nodo != null)
            {
                if (nodo->Id_Usuario == idUsuario)
                {
                    string marca = new string(nodo->Marca).TrimEnd('\0');
                    string modeloStr = new string(nodo->Modelo).TrimEnd('\0');
                    string placa = new string(nodo->Placa).TrimEnd('\0');
                    int modelo = int.Parse(modeloStr);

                    comboVehiculos.AppendText($"{nodo->Id} - {marca} {modelo} ({placa})");
                }
                nodo = nodo->Next;
            }
        }
    }

    private void MostrarRepuestos()
    {
        repuestosBox.Children.ToList().ForEach(w => repuestosBox.Remove(w));
        checkRepuestos.Clear();

        foreach (var rep in sistema.RepuestosAVL.ObtenerInOrden())
        {
            var check = new CheckButton($"{rep.Id} - {rep.Nombre} (Q{rep.Costo})");
            check.Toggled += OnCostoChanged;
            repuestosBox.PackStart(check, false, false, 2);
            checkRepuestos[rep.Id] = check;
        }
    }

    private void OnCostoChanged(object? sender, EventArgs e)
    {
        double total = 0;
        foreach (var (id, check) in checkRepuestos)
        {
            if (check.Active)
            {
                var rep = sistema.RepuestosAVL.BuscarNodoPorId(id);
                if (rep != null)
                    total += rep.Valor.Costo;
            }
        }

        lblCosto.Text = $"💲 Costo Total: Q{total:0.00}";
    }

    private void OnGenerarServicio(object? sender, EventArgs e)
    {
        if (comboUsuarios.ActiveText == null || comboVehiculos.ActiveText == null)
        {
            MostrarError("Debes seleccionar un usuario y un vehículo.");
            return;
        }

        if (!int.TryParse(entryIdServicio.Text.Trim(), out int idServicio))
        {
            MostrarError("El ID del servicio debe ser un número entero.");
            return;
        }

        if (sistema.Servicios.ExisteId(idServicio))
        {
            MostrarError($"Ya existe un servicio con el ID {idServicio}.");
            return;
        }

        int idVehiculo = int.Parse(comboVehiculos.ActiveText.Split(" - ")[0]);
        var repuestosSeleccionados = checkRepuestos
            .Where(c => c.Value.Active)
            .Select(c => c.Key)
            .ToList();

        if (!repuestosSeleccionados.Any())
        {
            MostrarError("Debes seleccionar al menos un repuesto.");
            return;
        }

        string detalles = txtDetalles.Buffer.Text.Trim();
        if (string.IsNullOrEmpty(detalles))
        {
            MostrarError("Los detalles del servicio no pueden estar vacíos.");
            return;
        }

        List<Repuesto> repuestos = new();
        foreach (int id in repuestosSeleccionados)
        {
            var nodo = sistema.RepuestosAVL.BuscarNodoPorId(id);
            if (nodo != null) repuestos.Add(nodo.Valor);
        }

        Servicio servicio = new Servicio(idServicio, repuestos, idVehiculo, detalles);
        sistema.Servicios.Insertar(servicio);

        int idFactura = sistema.Facturas.GenerarNuevoId();
        Factura factura = new Factura(idFactura, servicio.Id, servicio.Total);
        sistema.Facturas.Insertar(factura);

        new FacturaWindow(factura, servicio.Repuestos);
        MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok,
            "✅ Servicio y factura generados correctamente.");
        msg.Run();
        msg.Destroy();
        Destroy();
    }

    private void MostrarError(string mensaje)
    {
        MessageDialog msg = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, mensaje);
        msg.Run();
        msg.Destroy();
    }
}
}