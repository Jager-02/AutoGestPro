using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AutoGestPro.Models;
using AutoGestPro.DataStructures.ListaCircular;

namespace AutoGestPro.Business
{
    public class RepuestoManager
    {
        // Utilizamos la lista circular ya implementada para almacenar repuestos
        private ListaCircular repuestos;

        public RepuestoManager()
        {
            repuestos = new ListaCircular();
        }

        // Método para agregar un repuesto manualmente
        public void AddRepuesto(Repuesto rep)
        {
            // Convertimos los datos del objeto Repuesto a los parámetros esperados por la lista circular
            // Nota: El campo "Costo" se convierte a string para ajustarse al parámetro 'direccion'
            repuestos.Insertar(rep.ID, rep.Nombre_repuesto, rep.Detalles, rep.Costo.ToString());
        }

        // Método para eliminar un repuesto por su ID
        public void RemoveRepuesto(int id)
        {
            repuestos.Eliminar(id);
        }

        // Método para mostrar todos los repuestos en la lista circular
        public void ShowRepuestos()
        {
            repuestos.Mostrar();
        }

        // Método para cargar repuestos desde un archivo JSON
        public void LoadRepuestosFromJSON(string filePath)
        {
            try
            {
                string jsonString = File.ReadAllText(filePath);
                List<Repuesto>? lista = JsonSerializer.Deserialize<List<Repuesto>>(jsonString) ?? new List<Repuesto>();

                if (lista.Count == 0)
                {
                    Console.WriteLine("El archivo JSON no contiene repuestos.");
                    return;
                }

                foreach (var rep in lista)
                {
                    AddRepuesto(rep);
                }
                Console.WriteLine("Repuestos cargados correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al leer el archivo JSON: " + ex.Message);
            }
        }
    }
}
