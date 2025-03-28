using System;
using System.IO;
using AutoGestPro.Entidades;
using AutoGestPro.Estructuras;

namespace AutoGestPro.Reportes
{
    public class GenerarReporteServicios
    {
        public static void Generar(ArbolBinarioBusqueda servicios)
        {
            try
            {
                string dot = "digraph G {\n";
                dot += "rankdir=TB;\n";
                dot += "node [shape=box, style=filled, color=lightblue];\n";

                var raiz = typeof(ArbolBinarioBusqueda)
                    .GetField("raiz", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.GetValue(servicios);

                dot += GenerarDotDesdeNodo(raiz);

                dot += "}";

                string rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "Reportes");
                if (!Directory.Exists(rutaCarpeta))
                    Directory.CreateDirectory(rutaCarpeta);

                string rutaArchivoDot = Path.Combine(rutaCarpeta, "servicios.dot");
                File.WriteAllText(rutaArchivoDot, dot);

                string rutaImagen = Path.Combine(rutaCarpeta, "servicios.png");
                string comando = $"dot -Tpng \"{rutaArchivoDot}\" -o \"{rutaImagen}\"";
                System.Diagnostics.Process.Start("cmd.exe", "/C " + comando);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al generar el reporte de servicios: " + ex.Message);
            }
        }

        private static string GenerarDotDesdeNodo(object nodoObj)
        {
            if (nodoObj == null) return "";

            var tipoNodo = nodoObj.GetType();
            var servicio = (Servicio)tipoNodo.GetField("Valor").GetValue(nodoObj);
            var izquierdo = tipoNodo.GetField("Izquierda").GetValue(nodoObj);
            var derecho = tipoNodo.GetField("Derecha").GetValue(nodoObj);

            string etiqueta = $"\"Servicio {servicio.Id}\\nVehículo: {servicio.IdVehiculo}\\n";
            foreach (var repuesto in servicio.Repuestos)
            {
                etiqueta += $"{repuesto.Nombre} - Q{repuesto.Costo:0.00}\\n";
            }
            etiqueta += $"Total: Q{servicio.Total:0.00}\"";

            string dot = $"nodo{servicio.Id} [label={etiqueta}];\n";

            if (izquierdo != null)
            {
                var idIzq = ((Servicio)izquierdo.GetType().GetField("Valor").GetValue(izquierdo)).Id;
                dot += $"nodo{servicio.Id} -> nodo{idIzq};\n";
                dot += GenerarDotDesdeNodo(izquierdo);
            }

            if (derecho != null)
            {
                var idDer = ((Servicio)derecho.GetType().GetField("Valor").GetValue(derecho)).Id;
                dot += $"nodo{servicio.Id} -> nodo{idDer};\n";
                dot += GenerarDotDesdeNodo(derecho);
            }

            return dot;
        }
    }
}
