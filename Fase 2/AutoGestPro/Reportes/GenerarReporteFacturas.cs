using System;
using System.Diagnostics;
using System.IO;
using AutoGestPro.Estructuras;

namespace AutoGestPro.Reportes
{
    public class GenerarReporteFacturas
    {
        public static void Generar(BTree arbol)
        {
            try
            {
                // Crear carpeta de reportes si no existe
                string carpeta = Path.Combine(Directory.GetCurrentDirectory(), "Reportes");
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                // Ruta para los archivos
                string rutaDot = Path.Combine(carpeta, "facturas.dot");
                string rutaImg = Path.Combine(carpeta, "facturas.png");

                // Exportar el archivo .dot usando el método del árbol
                arbol.ExportarGraphviz(rutaDot);

                // Ejecutar Graphviz
                ProcessStartInfo psi = new ProcessStartInfo("dot", $"-Tpng \"{rutaDot}\" -o \"{rutaImg}\"")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                Process.Start(psi)?.WaitForExit();
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error al generar reporte de facturas: " + ex.Message);
            }
        }
    }
}
