using System;
using AutoGestPro.Estructuras;
using AutoGestPro.Estructuras.ListaSimple;
using AutoGestPro.Estructuras.ListaDoblementeEnlazada;
using AutoGestPro.Entidades;

namespace AutoGestPro.Estructuras
{
    public class NodoBinario
    {
        public Servicio Valor;
        public NodoBinario Izquierda;
        public NodoBinario Derecha;

        public NodoBinario(Servicio valor)
        {
            Valor = valor;
            Izquierda = null;
            Derecha = null;
        }
    }

    public class ArbolBinarioBusqueda
    {
        private NodoBinario raiz;

        public ArbolBinarioBusqueda()
        {
            raiz = null;
        }

        // -------------------- INSERCIÓN ---------------------
        public void Insertar(Servicio servicio)
        {
            raiz = InsertarRecursivo(raiz, servicio);
        }

        private NodoBinario InsertarRecursivo(NodoBinario actual, Servicio servicio)
        {
            if (actual == null)
                return new NodoBinario(servicio);

            if (servicio.Id < actual.Valor.Id)
                actual.Izquierda = InsertarRecursivo(actual.Izquierda, servicio);
            else if (servicio.Id > actual.Valor.Id)
                actual.Derecha = InsertarRecursivo(actual.Derecha, servicio);
            else
                Console.WriteLine($"[ERROR] Servicio con ID duplicado: {servicio.Id}");

            return actual;
        }

        // -------------------- BÚSQUEDA ---------------------
        public Servicio Buscar(int id)
        {
            var nodo = BuscarRecursivo(raiz, id);
            return nodo?.Valor;
        }

        private NodoBinario BuscarRecursivo(NodoBinario actual, int id)
        {
            if (actual == null || actual.Valor.Id == id)
                return actual;

            return id < actual.Valor.Id
                ? BuscarRecursivo(actual.Izquierda, id)
                : BuscarRecursivo(actual.Derecha, id);
        }

        // -------------------- RECORRIDOS ---------------------
        public void RecorridoInOrden()
        {
            Console.WriteLine("Recorrido InOrden:");
            InOrden(raiz);
            Console.WriteLine();
        }

        public void RecorridoPreOrden()
        {
            Console.WriteLine("Recorrido PreOrden:");
            PreOrden(raiz);
            Console.WriteLine();
        }

        public void RecorridoPostOrden()
        {
            Console.WriteLine("Recorrido PostOrden:");
            PostOrden(raiz);
            Console.WriteLine();
        }

        private void InOrden(NodoBinario nodo)
        {
            if (nodo != null)
            {
                InOrden(nodo.Izquierda);
                MostrarServicio(nodo.Valor);
                InOrden(nodo.Derecha);
            }
        }

        private void PreOrden(NodoBinario nodo)
        {
            if (nodo != null)
            {
                MostrarServicio(nodo.Valor);
                PreOrden(nodo.Izquierda);
                PreOrden(nodo.Derecha);
            }
        }

        private void PostOrden(NodoBinario nodo)
        {
            if (nodo != null)
            {
                PostOrden(nodo.Izquierda);
                PostOrden(nodo.Derecha);
                MostrarServicio(nodo.Valor);
            }
        }

        private void MostrarServicio(Servicio s)
        {
            Console.WriteLine($"ID: {s.Id}, Vehículo: {s.IdVehiculo}, Repuesto: {s.IdRepuesto}, Detalles: {s.Detalles}, Costo: Q{s.Costo}");
        }
    }
}
