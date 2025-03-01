using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AutoGestPro.Models;
using AutoGestPro.DataStructures.ListaSimple;

namespace AutoGestPro.Business
{
    public class UserManager
    {
        // Utilizamos la lista simple genérica para almacenar objetos de tipo Usuario
        private ListaSimple<Usuario> usuarios;

        public UserManager()
        {
            usuarios = new ListaSimple<Usuario>();
        }

        // Método para agregar un usuario manualmente a la lista
        public void AddUser(Usuario user)
        {
            usuarios.Insertar(user);
        }

        // Método para eliminar un usuario (Se compara con Equals)
        public void RemoveUser(Usuario user)
        {
            usuarios.Eliminar(user);
        }

        // Método para imprimir en consola todos los usuarios almacenados
        public void ShowUsers()
        {
            usuarios.Imprimir();
        }

        // Método para cargar usuarios desde un archivo JSON
        public void LoadUsersFromJSON(string filePath)
        {
            try
            {
                // Leer el contenido del archivo JSON
                string jsonString = File.ReadAllText(filePath);
                // Deserializar el JSON a una lista de objetos Usuario
                List<Usuario>? userList = JsonSerializer.Deserialize<List<Usuario>>(jsonString);
                if (userList == null)
                {
                    Console.WriteLine("El archivo JSON no contiene usuarios.");
                    return;
                }
                else
                {
                    // Agregar cada usuario a la lista
                    foreach (Usuario user in userList)
                    {
                        AddUser(user);
                    }
                    Console.WriteLine("Usuarios cargados exitosamente.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al cargar usuarios desde el archivo JSON: " + ex.Message);
            }
        }

        // Método para buscar un usuario por ID
        public Usuario? BuscarUsuario(int id)
        {
            return usuarios.Buscar(u => u.ID == id);
        }
    }
}
