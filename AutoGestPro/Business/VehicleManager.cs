using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AutoGestPro.DataStructures.ListaDoblementeEnlazada;
using AutoGestPro.Models;

namespace AutoGestPro.Business
{
    public unsafe class VehicleManager
    {
        private ListaDoblementeEnlazada vehiculos;

        public VehicleManager()
        {
            vehiculos = new ListaDoblementeEnlazada();
        }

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

        public void InsertVehicle(Vehiculo vehiculo)
        {
            vehiculos.Insertar(
                vehiculo.ID,
                vehiculo.ID_Usuario,
                vehiculo.Marca,
                vehiculo.Modelo,
                vehiculo.Placa
            );
        }

        /// <summary>
        /// Retorna un Vehiculo? si se encuentra el ID en la lista, de lo contrario null.
        /// </summary>
        public Vehiculo? BuscarVehiculo(int id)
        {
            var nodo = vehiculos.Buscar(id);
            if (nodo == null) return null;

            // Extraer datos del nodo
            string marca = new string(nodo->Marca).TrimEnd('\0');
            string modeloStr = new string(nodo->Modelo).TrimEnd('\0');
            string placa = new string(nodo->Placa).TrimEnd('\0');

            int idUsuario = nodo->Id_Usuario;
            int modelo = int.Parse(modeloStr);

            return new Vehiculo(nodo->Id, idUsuario, marca, modelo, placa);
        }

        public void ShowVehicles()
        {
            vehiculos.Mostrar();
        }

        public void RemoveVehicle(int id)
        {
            vehiculos.Eliminar(id);
        }
    }
}
