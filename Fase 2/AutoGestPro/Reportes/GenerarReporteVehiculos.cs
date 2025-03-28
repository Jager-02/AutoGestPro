using System.Diagnostics;
using System.Text;
using AutoGestPro.Entidades;
using AutoGestPro.Core;

namespace AutoGestPro.Reportes
{
    public static class GenerarReporteVehiculos
    {
        public unsafe static void Generar(EstructuraDatos sistema)
        {
            var lista = sistema.Vehiculos;
            var actual = lista.ObtenerCabeza();

            StringBuilder dot = new StringBuilder();
            dot.AppendLine("digraph G {");
            dot.AppendLine("rankdir=LR;");
            dot.AppendLine("node [shape=record, style=filled, fillcolor=lightgoldenrod1];");

            int contador = 0;

            // Generar nodos con los datos del vehículo
            unsafe
            {
                while (actual != null)
                {
                    string marca = new string(actual->Marca).TrimEnd('\0');
                    string modelo = new string(actual->Modelo).TrimEnd('\0');
                    string placa = new string(actual->Placa).TrimEnd('\0');

                    string etiqueta = $"Vehículo {contador}\\nID: {actual->Id}\\nMarca: {marca}\\nModelo: {modelo}\\nPlaca: {placa}\\nUsuario: {actual->Id_Usuario}";
                    dot.AppendLine($"nodo{contador} [label=\"{etiqueta}\"];");

                    contador++;
                    actual = actual->Next;
                }
            }

            // Generar conexiones doblemente enlazadas
            for (int i = 0; i < contador - 1; i++)
            {
                dot.AppendLine($"nodo{i} -> nodo{i + 1} [dir=both];");
            }

            dot.AppendLine("}");

            // Guardar archivo .dot
            string carpeta = "Reportes";
            Directory.CreateDirectory(carpeta);
            string pathDot = Path.Combine(carpeta, "vehiculos.dot");
            File.WriteAllText(pathDot, dot.ToString());

            // Ejecutar Graphviz para generar el PNG
            string pathPng = Path.Combine(carpeta, "vehiculos.png");
            var psi = new ProcessStartInfo("dot", $"-Tpng \"{pathDot}\" -o \"{pathPng}\"")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            Process.Start(psi)?.WaitForExit();
        }
    }
}
