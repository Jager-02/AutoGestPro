using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AutoGestPro.DataStructures.ListaDoblementeEnlazada;  // Ajusta el namespace según tu proyecto
using AutoGestPro.Models;

namespace AutoGestPro.Business
{
    public class VehicleManager
    {
        private ListaDoblementeEnlazada vehiculos; // Tu estructura de datos (doblemente enlazada)

        public VehicleManager()
        {
            vehiculos = new ListaDoblementeEnlazada();
        }

        // Carga masiva desde JSON
        public void LoadVehiclesFromJSON(string filePath)
        {
            try
            {
                string jsonString = File.ReadAllText(filePath);
                // Podría retornar null, así que lo declaramos como nullable o usamos ?? para manejarlo
                List<Vehiculo>? vehiculosList = JsonSerializer.Deserialize<List<Vehiculo>>(jsonString) ?? new List<Vehiculo>();

                if (vehiculosList.Count == 0)
                {
                    Console.WriteLine("El archivo JSON no contiene vehículos.");
                    return;
                }

                foreach (var veh in vehiculosList)
                {
                    InsertVehicle(veh);
                }
                Console.WriteLine("Vehículos cargados correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al leer el archivo JSON: " + ex.Message);
            }
        }

        // Insertar un vehículo en la lista doblemente enlazada
        public void InsertVehicle(Vehiculo vehiculo)
        {
            // Ajusta los parámetros de acuerdo con tu implementación de Insertar()
            vehiculos.Insertar(vehiculo.ID, vehiculo.Marca, vehiculo.ID_Usuario.ToString(), vehiculo.Placa);
            // OJO: Tu clase ListaDoblementeEnlazada usa parámetros de tipo string / int 
            // en el constructor del nodo, así que ajústalo a tu implementación real.
        }

        // Mostrar los vehículos
        public void ShowVehicles()
        {
            vehiculos.Mostrar(); 
            // Si 'Mostrar()' imprime los datos con ToString(),
            // asegúrate de que tu estructura de datos llame a vehiculo.ToString().
        }

        // Eliminar vehículo por ID (ajustar a tu implementación)
        public void RemoveVehicle(int id)
        {
            vehiculos.Eliminar(id);
        }
    }
}
