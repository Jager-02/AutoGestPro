using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using AutoGestPro.Core;
using AutoGestPro.Estructuras.Blockchain;
using AutoGestPro.Entidades;

namespace AutoGestPro.Reportes
{
    public static class GenerarReporteUsuarios
    {
        public static void Generar(EstructuraDatos sistema)
        {
            var blockchain = sistema.Usuarios.Blockchain;
            if (blockchain == null || blockchain.Cadena == null || blockchain.Cadena.Count == 0)
                return;

            StringBuilder dot = new StringBuilder();
            dot.AppendLine("digraph BlockchainUsuarios {");
            dot.AppendLine("rankdir=LR;");
            dot.AppendLine("node [shape=box, style=filled, fillcolor=lightblue];");

            for (int i = 0; i < blockchain.Cadena.Count; i++)
            {
                Bloque bloque = blockchain.Cadena[i];
                string nombre = bloque.Data?.Nombres ?? "N/A";
                string correo = bloque.Data?.Correo ?? "N/A";
                string hash = bloque.Hash.Length >= 6 ? bloque.Hash.Substring(0, 6) : bloque.Hash;
                string label = $"\"{bloque.Index}\\n{nombre}\\n{correo}\\nHash: {hash}\"";

                dot.AppendLine($"bloque{i} [label={label}];");

                if (i > 0)
                {
                    dot.AppendLine($"bloque{i - 1} -> bloque{i};");
                }
            }

            dot.AppendLine("}");

            string carpeta = Path.Combine(Directory.GetCurrentDirectory(), "Reportes");
            Directory.CreateDirectory(carpeta);

            string rutaDot = Path.Combine(carpeta, "usuarios.dot");
            string rutaImg = Path.Combine(carpeta, "usuarios.png");

            File.WriteAllText(rutaDot, dot.ToString());

            var psi = new ProcessStartInfo("dot", $"-Tpng \"{rutaDot}\" -o \"{rutaImg}\"")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            Process.Start(psi)?.WaitForExit();
        }
    }
}
