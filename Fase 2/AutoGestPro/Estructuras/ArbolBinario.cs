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
            Console.WriteLine($"ID: {s.Id}, Vehículo: {s.IdVehiculo}, Detalles: {s.Detalles}");

            Console.WriteLine("🔧 Repuestos utilizados:");
            foreach (var r in s.Repuestos)
            {
                Console.WriteLine($"  • {r.Nombre} - Q{r.Costo:0.00}");
            }

            Console.WriteLine($"💰 Total: Q{s.Total:0.00}");
        }
        public int GenerarNuevoId()
        {
            return MaximoId(raiz) + 1;
        }

        private int MaximoId(NodoBinario? nodo)
        {
            if (nodo == null) return 0;
            return Math.Max(nodo.Valor.Id, Math.Max(MaximoId(nodo.Izquierda), MaximoId(nodo.Derecha)));
        }

        public Servicio? BuscarPorId(int id)
        {
            return Buscar(id);
        }

        public List<Servicio> ObtenerInOrden()
        {
            List<Servicio> lista = new();
            InOrden(raiz, lista);
            return lista;
        }

        public List<Servicio> ObtenerPreOrden()
        {
            List<Servicio> lista = new();
            PreOrden(raiz, lista);
            return lista;
        }

        public List<Servicio> ObtenerPostOrden()
        {
            List<Servicio> lista = new();
            PostOrden(raiz, lista);
            return lista;
        }

        private void InOrden(NodoBinario nodo, List<Servicio> lista)
        {
            if (nodo != null)
            {
                InOrden(nodo.Izquierda, lista);
                lista.Add(nodo.Valor);
                InOrden(nodo.Derecha, lista);
            }
        }

        private void PreOrden(NodoBinario nodo, List<Servicio> lista)
        {
            if (nodo != null)
            {
                lista.Add(nodo.Valor);
                PreOrden(nodo.Izquierda, lista);
                PreOrden(nodo.Derecha, lista);
            }
        }

        private void PostOrden(NodoBinario nodo, List<Servicio> lista)
        {
            if (nodo != null)
            {
                PostOrden(nodo.Izquierda, lista);
                PostOrden(nodo.Derecha, lista);
                lista.Add(nodo.Valor);
            }
        }

        public bool ExisteId(int id)
        {
            return BuscarPorId(id) != null;
        }
    }
}
