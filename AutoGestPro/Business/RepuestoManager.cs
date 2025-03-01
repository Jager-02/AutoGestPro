using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AutoGestPro.Models;
using AutoGestPro.DataStructures.ListaCircular;

namespace AutoGestPro.Business
{
    public unsafe class RepuestoManager
    {
        private ListaCircular repuestos;

        public RepuestoManager()
        {
            repuestos = new ListaCircular();
        }

        public void AddRepuesto(Repuesto rep)
        {
            repuestos.Insertar(rep.ID, rep.Nombre_repuesto, rep.Detalles, rep.Costo.ToString());
        }

        public void RemoveRepuesto(int id)
        {
            repuestos.Eliminar(id);
        }

        public void ShowRepuestos()
        {
            repuestos.Mostrar();
        }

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

        /// <summary>
        /// Retorna un Repuesto? (null si no existe) buscando en la lista circular.
        /// </summary>
        public Repuesto? BuscarRepuesto(int id)
        {
            var nodo = repuestos.Buscar(id);
            if (nodo == null)
                return null;

            // Extraer la información del nodo
            string nombre = new string(nodo->RepuestoName).TrimEnd('\0');
            string detalles = new string(nodo->Detalles).TrimEnd('\0');
            double costo = double.Parse(new string(nodo->Costo).TrimEnd('\0'));

            return new Repuesto(nodo->Id, nombre, detalles, costo);
        }
    }
}
