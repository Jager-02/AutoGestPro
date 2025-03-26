using System;
using AutoGestPro.Estructuras;
using AutoGestPro.Estructuras.ListaSimple;
using AutoGestPro.Estructuras.ListaDoblementeEnlazada;
using AutoGestPro.Entidades;

namespace AutoGestPro.Estructuras
{
    public class NodoAVL
    {
        public Repuesto Valor;
        public NodoAVL Izquierda;
        public NodoAVL Derecha;
        public int Altura;

        public NodoAVL(Repuesto valor)
        {
            Valor = valor;
            Izquierda = null;
            Derecha = null;
            Altura = 1;
        }
    }

    public class ArbolAVL
    {
        private NodoAVL raiz;

        public ArbolAVL()
        {
            raiz = null;
        }

        private int ObtenerAltura(NodoAVL nodo)
        {
            return nodo == null ? 0 : nodo.Altura;
        }

        private int ObtenerFactorBalance(NodoAVL nodo)
        {
            return nodo == null ? 0 : ObtenerAltura(nodo.Izquierda) - ObtenerAltura(nodo.Derecha);
        }

        private void ActualizarAltura(NodoAVL nodo)
        {
            nodo.Altura = Math.Max(ObtenerAltura(nodo.Izquierda), ObtenerAltura(nodo.Derecha)) + 1;
        }

        private NodoAVL RotarDerecha(NodoAVL y)
        {
            NodoAVL x = y.Izquierda;
            NodoAVL T2 = x.Derecha;

            x.Derecha = y;
            y.Izquierda = T2;

            ActualizarAltura(y);
            ActualizarAltura(x);

            return x;
        }

        private NodoAVL RotarIzquierda(NodoAVL x)
        {
            NodoAVL y = x.Derecha;
            NodoAVL T2 = y.Izquierda;

            y.Izquierda = x;
            x.Derecha = T2;

            ActualizarAltura(x);
            ActualizarAltura(y);

            return y;
        }

        // -------------------- INSERCIÓN ---------------------
        public void Insertar(Repuesto repuesto)
        {
            raiz = InsertarRecursivo(raiz, repuesto);
        }

        private NodoAVL InsertarRecursivo(NodoAVL nodo, Repuesto repuesto)
        {
            if (nodo == null)
                return new NodoAVL(repuesto);

            if (repuesto.Id < nodo.Valor.Id)
                nodo.Izquierda = InsertarRecursivo(nodo.Izquierda, repuesto);
            else if (repuesto.Id > nodo.Valor.Id)
                nodo.Derecha = InsertarRecursivo(nodo.Derecha, repuesto);
            else
                return nodo; // Duplicado

            ActualizarAltura(nodo);
            return Balancear(nodo, repuesto.Id);
        }

        // -------------------- ELIMINACIÓN ---------------------
        public void Eliminar(int id)
        {
            raiz = EliminarRecursivo(raiz, id);
        }

        private NodoAVL EliminarRecursivo(NodoAVL nodo, int id)
        {
            if (nodo == null) return null;

            if (id < nodo.Valor.Id)
                nodo.Izquierda = EliminarRecursivo(nodo.Izquierda, id);
            else if (id > nodo.Valor.Id)
                nodo.Derecha = EliminarRecursivo(nodo.Derecha, id);
            else
            {
                // Nodo con un solo hijo o sin hijos
                if (nodo.Izquierda == null)
                    return nodo.Derecha;
                else if (nodo.Derecha == null)
                    return nodo.Izquierda;

                // Nodo con dos hijos: buscar el sucesor in-order
                NodoAVL sucesor = ObtenerMinimo(nodo.Derecha);
                nodo.Valor = sucesor.Valor;
                nodo.Derecha = EliminarRecursivo(nodo.Derecha, sucesor.Valor.Id);
            }

            ActualizarAltura(nodo);
            return Balancear(nodo, id);
        }

        private NodoAVL ObtenerMinimo(NodoAVL nodo)
        {
            while (nodo.Izquierda != null)
                nodo = nodo.Izquierda;
            return nodo;
        }

        // -------------------- BALANCEO ---------------------
        private NodoAVL Balancear(NodoAVL nodo, int id)
        {
            int balance = ObtenerFactorBalance(nodo);

            if (balance > 1 && id < nodo.Izquierda.Valor.Id)
                return RotarDerecha(nodo);

            if (balance < -1 && id > nodo.Derecha.Valor.Id)
                return RotarIzquierda(nodo);

            if (balance > 1 && id > nodo.Izquierda.Valor.Id)
            {
                nodo.Izquierda = RotarIzquierda(nodo.Izquierda);
                return RotarDerecha(nodo);
            }

            if (balance < -1 && id < nodo.Derecha.Valor.Id)
            {
                nodo.Derecha = RotarDerecha(nodo.Derecha);
                return RotarIzquierda(nodo);
            }

            return nodo;
        }

        // -------------------- BÚSQUEDA ---------------------
        public Repuesto Buscar(int id)
        {
            NodoAVL nodo = BuscarRecursivo(raiz, id);
            return nodo?.Valor;
        }

        private NodoAVL BuscarRecursivo(NodoAVL nodo, int id)
        {
            if (nodo == null || nodo.Valor.Id == id)
                return nodo;

            if (id < nodo.Valor.Id)
                return BuscarRecursivo(nodo.Izquierda, id);
            else
                return BuscarRecursivo(nodo.Derecha, id);
        }

        // -------------------- RECORRIDOS ---------------------
        public void RecorridoInOrden()
        {
            Console.WriteLine("Recorrido InOrden:");
            RecorridoInOrdenRec(raiz);
            Console.WriteLine();
        }

        public void RecorridoPreOrden()
        {
            Console.WriteLine("Recorrido PreOrden:");
            RecorridoPreOrdenRec(raiz);
            Console.WriteLine();
        }

        public void RecorridoPostOrden()
        {
            Console.WriteLine("Recorrido PostOrden:");
            RecorridoPostOrdenRec(raiz);
            Console.WriteLine();
        }

        private void RecorridoInOrdenRec(NodoAVL nodo)
        {
            if (nodo != null)
            {
                RecorridoInOrdenRec(nodo.Izquierda);
                MostrarRepuesto(nodo.Valor);
                RecorridoInOrdenRec(nodo.Derecha);
            }
        }

        private void RecorridoPreOrdenRec(NodoAVL nodo)
        {
            if (nodo != null)
            {
                MostrarRepuesto(nodo.Valor);
                RecorridoPreOrdenRec(nodo.Izquierda);
                RecorridoPreOrdenRec(nodo.Derecha);
            }
        }

        private void RecorridoPostOrdenRec(NodoAVL nodo)
        {
            if (nodo != null)
            {
                RecorridoPostOrdenRec(nodo.Izquierda);
                RecorridoPostOrdenRec(nodo.Derecha);
                MostrarRepuesto(nodo.Valor);
            }
        }

        private void MostrarRepuesto(Repuesto r)
        {
            Console.WriteLine($"ID: {r.Id}, Nombre: {r.Nombre}, Detalles: {r.Detalles}, Costo: Q{r.Costo}");
        }
    }
}
