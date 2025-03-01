using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using AutoGestPro.Business;
using AutoGestPro.Models;

namespace AutoGestPro.Reportes
{
    public class GraphvizGenerator
    {
        private ServicioManager servicioManager;
        private VehicleManager vehicleManager;
        private RepuestoManager repuestoManager;
        private UserManager userManager;
        private FacturaManager facturaManager;
        private BitacoraManager bitacoraManager;

        public GraphvizGenerator(
            ServicioManager servicioManager,
            VehicleManager vehicleManager,
            RepuestoManager repuestoManager,
            UserManager userManager,
            FacturaManager facturaManager,
            BitacoraManager bitacoraManager)
        {
            this.servicioManager = servicioManager;
            this.vehicleManager = vehicleManager;
            this.repuestoManager = repuestoManager;
            this.userManager = userManager;
            this.facturaManager = facturaManager;
            this.bitacoraManager = bitacoraManager;
        }

        public void GenerarReportes()
        {
            // Generar Top 5 Vehículos con más servicios
            GenerarReporteTopMasServicios();

            // Generar Top 5 Vehículos más antiguos
            GenerarReporteTopMasAntiguos();

            Console.WriteLine("Reportes generados (GraphvizGenerator).");
        }

        private void GenerarReporteTopMasServicios()
        {
            var servicios = servicioManager.GetAllServices();
            var topServicios = servicios.GroupBy(s => s.Id_Vehiculo)
                                        .Select(g => new { VehId = g.Key, Count = g.Count() })
                                        .OrderByDescending(x => x.Count)
                                        .Take(5)
                                        .ToList();

            var listaTop = new List<(Vehiculo veh, int count)>();
            foreach (var item in topServicios)
            {
                var veh = vehicleManager.BuscarVehiculo(item.VehId);
                if (veh != null)
                    listaTop.Add((veh, item.Count));
            }

            string dotContent = GenerarDotTopMasServicios(listaTop);
            string dotFile = "TopMasServicios.dot";
            System.IO.File.WriteAllText(dotFile, dotContent);
            EjecutarGraphviz(dotFile, "TopMasServicios.png");
        }

        private void GenerarReporteTopMasAntiguos()
        {
            var vehiculos = vehicleManager.ObtenerVehiculos(); 
            var topAntiguos = vehiculos.OrderBy(v => v.Modelo).Take(5).ToList();

            string dotContent = GenerarDotTopMasAntiguos(topAntiguos);
            string dotFile = "TopMasAntiguos.dot";
            System.IO.File.WriteAllText(dotFile, dotContent);
            EjecutarGraphviz(dotFile, "TopMasAntiguos.png");
        }

        private string GenerarDotTopMasServicios(List<(Vehiculo veh, int count)> topList)
        {
            string dot = "digraph TopMasServicios {\n" +
                         "node [shape=plaintext];\n" +
                         "tabla [label=<\n" +
                         "<table border='1' cellborder='1' cellspacing='0'>\n" +
                         "<tr><td colspan='3'><b>Top 5 Vehículos con más servicios</b></td></tr>\n" +
                         "<tr><td><b>ID</b></td><td><b>Vehículo</b></td><td><b>Servicios</b></td></tr>\n";

            foreach (var item in topList)
            {
                dot += $"<tr><td>{item.veh.ID}</td><td>{item.veh.Marca} {item.veh.Modelo} ({item.veh.Placa})</td><td>{item.count}</td></tr>\n";
            }
            dot += "</table>\n>];\n}";
            return dot;
        }

        private string GenerarDotTopMasAntiguos(List<Vehiculo> topList)
        {
            string dot = "digraph TopMasAntiguos {\n" +
                         "node [shape=plaintext];\n" +
                         "tabla [label=<\n" +
                         "<table border='1' cellborder='1' cellspacing='0'>\n" +
                         "<tr><td colspan='3'><b>Top 5 Vehículos más antiguos</b></td></tr>\n" +
                         "<tr><td><b>ID</b></td><td><b>Vehículo</b></td><td><b>Modelo</b></td></tr>\n";
            foreach (var veh in topList)
            {
                dot += $"<tr><td>{veh.ID}</td><td>{veh.Marca} {veh.Modelo} ({veh.Placa})</td><td>{veh.Modelo}</td></tr>\n";
            }
            dot += "</table>\n>];\n}";
            return dot;
        }

        private void EjecutarGraphviz(string dotFile, string pngFile)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "dot",
                Arguments = $"-Tpng {dotFile} -o {pngFile}",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true
            };

            using (Process? process = Process.Start(startInfo))
            {
                // Evitamos advertencia de null con 'process?'
                process?.WaitForExit();
            }
        }
    }
}
