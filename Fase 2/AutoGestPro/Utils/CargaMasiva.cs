using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using AutoGestPro.Entidades;
using AutoGestPro.Estructuras;
using AutoGestPro.Estructuras.ListaSimple;
using AutoGestPro.Estructuras.ListaDoblementeEnlazada;
using AutoGestPro.Estructuras.ArbolAVL;

namespace AutoGestPro.Utils
{
    public static unsafe class CargaMasiva
    {
        public static void CargarUsuarios(string path, ListaSimple<Usuario> listaUsuarios)
        {
            try
            {
                string json = File.ReadAllText(path);
                List<Usuario> nuevos = JsonConvert.DeserializeObject<List<Usuario>>(json) ?? new List<Usuario>();

                foreach (var user in nuevos)
                {
                    // Validación: ID y Correo deben ser únicos
                    var existente = listaUsuarios.Buscar(u =>
                        u.Id == user.Id || u.Correo.Equals(user.Correo, StringComparison.OrdinalIgnoreCase)
                    );
                    if (existente == null)
                    {
                        listaUsuarios.Insertar(user);
                        Console.WriteLine($"Usuario agregado: {user.Correo}");
                    }
                    else
                    {
                        Console.WriteLine($"[ERROR] Usuario duplicado: {user.Correo}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error al cargar usuarios: {ex.Message}");
            }
        }

        public static void CargarVehiculos(string path, ListaDoblementeEnlazada listaVehiculos, ListaSimple<Usuario> listaUsuarios)
        {
            try
            {
                string json = File.ReadAllText(path);
                List<Vehiculo> nuevos = JsonConvert.DeserializeObject<List<Vehiculo>>(json) ?? new List<Vehiculo>();

                foreach (var veh in nuevos)
                {
                    // Validación: verificar que el usuario existe
                    var usuario = listaUsuarios.Buscar(u => u.Id == veh.IdUsuario);
                    if (usuario != null)
                    {
                        // Validación: verificar que ID del vehículo no esté duplicado
                        var duplicado = listaVehiculos.Buscar(veh.Id);
                        if (duplicado == null)
                        {
                            listaVehiculos.Insertar(veh.Id, veh.IdUsuario, veh.Marca, veh.Modelo, veh.Placa);
                            Console.WriteLine($"Vehículo agregado: {veh.Placa}");
                        }
                        else
                        {
                            Console.WriteLine($"[ERROR] ID de vehículo duplicado: {veh.Id}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[ERROR] Usuario con ID {veh.IdUsuario} no encontrado para el vehículo {veh.Placa}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error al cargar vehículos: {ex.Message}");
            }
        }

        public static void CargarRepuestos(string path, ArbolAVL arbolAVL)
        {
            try
            {
                string json = File.ReadAllText(path);
                List<Repuesto> nuevos = JsonConvert.DeserializeObject<List<Repuesto>>(json) ?? new List<Repuesto>();

                foreach (var rep in nuevos)
                {
                    // Aquí deberías adaptar si vas a guardar el objeto completo y no solo el ID
                    arbolAVL.Insertar(rep);
                    Console.WriteLine($"Repuesto agregado: {rep.Nombre} (ID: {rep.Id})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error al cargar repuestos: {ex.Message}");
            }
        }
    }
}
