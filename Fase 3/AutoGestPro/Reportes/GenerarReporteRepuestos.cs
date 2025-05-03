using System;
using System.Diagnostics;
using System.IO;
using AutoGestPro.Estructuras.ArbolAVL;
using AutoGestPro.Entidades;

namespace AutoGestPro.Reportes
{
    public class GenerarReporteRepuestos
    {
        public static void Generar(ArbolAVL arbol)
        {
            string dot = "digraph G {\n" +
                         "node [shape=box, style=filled, color=lightblue];\n" +
                         arbol.GenerarNodosDot() + "\n}";

            string rutaDot = Path.Combine("Reportes", "repuestos.dot");
            string rutaImagen = Path.Combine("Reportes", "repuestos.png");

            // Asegurar que el directorio existe
            Directory.CreateDirectory("Reportes");

            File.WriteAllText(rutaDot, dot);

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "dot",
                Arguments = $"-Tpng \"{rutaDot}\" -o \"{rutaImagen}\"",
                RedirectStandardOutput = false,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            Process.Start(psi);
        }
    }
}