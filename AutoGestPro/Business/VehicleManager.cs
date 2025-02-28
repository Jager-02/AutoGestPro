using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AutoGestPro.DataStructures.ListaDoblementeEnlazada;
using AutoGestPro.Models;

namespace AutoGestPro.Business
{
    public class VehicleManager
    {
        private ListaDoblementeEnlazada vehiculos;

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
            // Ajustamos la llamada a Insertar según la nueva firma
            vehiculos.Insertar(
                vehiculo.ID,          // int id
                vehiculo.ID_Usuario,  // int idUsuario
                vehiculo.Marca,       // string marca
                vehiculo.Modelo,      // int modelo (el año)
                vehiculo.Placa        // string placa
            );
        }

        // Mostrar los vehículos
        public void ShowVehicles()
        {
            vehiculos.Mostrar();
        }

        // Eliminar vehículo por ID
        public void RemoveVehicle(int id)
        {
            vehiculos.Eliminar(id);
        }
    }
}