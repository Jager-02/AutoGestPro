using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AutoGestPro.Entidades;

namespace AutoGestPro.Estructuras.ListaDoblementeEnlazada

{
    public unsafe class ListaDoblementeEnlazada
    {
        private Node* head;
        private Node* tail;

        public ListaDoblementeEnlazada()
        {
            head = null;
            tail = null;
        }

        public void Insertar(int id, int idUsuario, string marca, int modelo, string placa)
        {
            Node* nuevoNodo = (Node*)NativeMemory.Alloc((nuint)sizeof(Node));
            *nuevoNodo = new Node(id, idUsuario, marca, modelo, placa);

            if (head == null)
            {
                head = tail = nuevoNodo;
            }
            else
            {
                tail->Next = nuevoNodo;
                nuevoNodo->Prev = tail;
                tail = nuevoNodo;
            }
        }

        public Node* Buscar(int id)
        {
            Node* actual = head;
            while (actual != null)
            {
                if (actual->Id == id)
                    return actual;
                actual = actual->Next;
            }
            return null;
        }

        public void Eliminar(int id)
        {
            Node* actual = head;
            while (actual != null)
            {
                if (actual->Id == id)
                {
                    if (actual->Prev != null)
                        actual->Prev->Next = actual->Next;
                    else
                        head = actual->Next;

                    if (actual->Next != null)
                        actual->Next->Prev = actual->Prev;
                    else
                        tail = actual->Prev;

                    NativeMemory.Free(actual);
                    return;
                }
                actual = actual->Next;
            }
        }

        public void Mostrar()
        {
            Node* actual = head;
            while (actual != null)
            {
                // Mostramos un toString básico
                Console.WriteLine(actual->ToString());
                actual = actual->Next;
            }
        }

        public void MostrarReversa()
        {
            Node* actual = tail;
            while (actual != null)
            {
                Console.WriteLine(actual->ToString());
                actual = actual->Prev;
            }
        }

        // Retorna todos los vehículos en forma de lista, copiando manualmente
        public List<Vehiculo> ObtenerTodos()
        {
            List<Vehiculo> lista = new List<Vehiculo>();
            Node* actual = head;
            while (actual != null)
            {
                // 1) Copiamos 'Marca'
                char[] marcaArr = new char[20];
                for (int i = 0; i < 20; i++)
                {
                    marcaArr[i] = actual->Marca[i];
                }
                string marca = new string(marcaArr).TrimEnd('\0');

                // 2) Copiamos 'Modelo'
                char[] modeloArr = new char[5];
                for (int i = 0; i < 5; i++)
                {
                    modeloArr[i] = actual->Modelo[i];
                }
                string modeloStr = new string(modeloArr).TrimEnd('\0');

                // 3) Copiamos 'Placa'
                char[] placaArr = new char[10];
                for (int i = 0; i < 10; i++)
                {
                    placaArr[i] = actual->Placa[i];
                }
                string placa = new string(placaArr).TrimEnd('\0');

                // Convertimos modeloStr a int
                int modelo = int.Parse(modeloStr);

                Vehiculo veh = new Vehiculo(
                    actual->Id,
                    actual->Id_Usuario,
                    marca,
                    modelo,
                    placa
                );
                lista.Add(veh);

                actual = actual->Next;
            }
            return lista;
        }

        public int GenerarNuevoId()
        {
            int max = 0;
            Node* actual = head;
            while (actual != null)
            {
                if (actual->Id > max)
                    max = actual->Id;
                actual = actual->Next;
            }
            return max + 1;
        }

        public Node* ObtenerCabeza()
        {
            return head;
        }
        
        ~ListaDoblementeEnlazada()
        {
            Node* actual = head;
            while (actual != null)
            {
                Node* temp = actual;
                actual = actual->Next;
                NativeMemory.Free(temp);
            }
        }
    }
}
