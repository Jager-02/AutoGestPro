using System.Diagnostics;
using System.Text;
using AutoGestPro.Entidades;
using AutoGestPro.Estructuras.ListaSimple; // Asegura que este using esté correctamente definido
using AutoGestPro.Core;

namespace AutoGestPro.Reportes
{
    public static class GenerarReporteUsuarios
    {
        public static void Generar(EstructuraDatos sistema)
        {
            var usuarios = sistema.Usuarios;
            var nodo = usuarios.ObtenerCabeza();

            StringBuilder dot = new StringBuilder();
            dot.AppendLine("digraph G {");
            dot.AppendLine("rankdir=LR;");
            dot.AppendLine("node [shape=record, style=filled, fillcolor=lightblue];");

            int contador = 0;

            // Generar nodos
            while (nodo != null)
            {
                var usuario = nodo.Data; // Accede a 'Data', no a 'Valor'
                string etiqueta = $"Usuario {contador}\\nID: {usuario.Id}\\n{usuario.Nombres}\\n{usuario.Correo}";
                dot.AppendLine($"nodo{contador} [label=\"{etiqueta}\"];");
                contador++;
                nodo = nodo.Sig;
            }

            // Generar conexiones
            for (int i = 0; i < contador - 1; i++)
            {
                dot.AppendLine($"nodo{i} -> nodo{i + 1};");
            }

            dot.AppendLine("}");

            // Guardar archivo DOT
            string carpetaReportes = "Reportes";
            Directory.CreateDirectory(carpetaReportes);
            string dotPath = Path.Combine(carpetaReportes, "usuarios.dot");
            File.WriteAllText(dotPath, dot.ToString());

            // Ejecutar Graphviz
            string pngPath = Path.Combine(carpetaReportes, "usuarios.png");
            ProcessStartInfo psi = new ProcessStartInfo("dot", $"-Tpng \"{dotPath}\" -o \"{pngPath}\"");
            psi.RedirectStandardOutput = true;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            Process.Start(psi)?.WaitForExit();
        }
    }
}