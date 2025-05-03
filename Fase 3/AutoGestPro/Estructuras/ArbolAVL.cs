using System;
using AutoGestPro.Entidades;
using System.Collections.Generic;

namespace AutoGestPro.Estructuras.ArbolAVL
{
    public class NodoAVL
    {
        public Repuesto Valor;
        public NodoAVL? Izquierda;
        public NodoAVL? Derecha;
        public int Altura;

        public NodoAVL(Repuesto valor)
        {
            Valor = valor;
            Altura = 1;
        }
    }

    public class ArbolAVL
    {
        private NodoAVL? raiz;

        private int ObtenerAltura(NodoAVL? nodo)
        {
            return nodo?.Altura ?? 0;
        }

        private int ObtenerBalance(NodoAVL? nodo)
        {
            return nodo == null ? 0 : ObtenerAltura(nodo.Izquierda) - ObtenerAltura(nodo.Derecha);
        }

        private NodoAVL RotarDerecha(NodoAVL y)
        {
            NodoAVL x = y.Izquierda!;
            NodoAVL T2 = x.Derecha!;

            x.Derecha = y;
            y.Izquierda = T2;

            y.Altura = Math.Max(ObtenerAltura(y.Izquierda), ObtenerAltura(y.Derecha)) + 1;
            x.Altura = Math.Max(ObtenerAltura(x.Izquierda), ObtenerAltura(x.Derecha)) + 1;

            return x;
        }

        private NodoAVL RotarIzquierda(NodoAVL x)
        {
            NodoAVL y = x.Derecha!;
            NodoAVL T2 = y.Izquierda!;

            y.Izquierda = x;
            x.Derecha = T2;

            x.Altura = Math.Max(ObtenerAltura(x.Izquierda), ObtenerAltura(x.Derecha)) + 1;
            y.Altura = Math.Max(ObtenerAltura(y.Izquierda), ObtenerAltura(y.Derecha)) + 1;

            return y;
        }

        public void Insertar(Repuesto valor)
        {
            raiz = Insertar(raiz, valor);
        }

        private NodoAVL Insertar(NodoAVL? nodo, Repuesto valor)
        {
            if (nodo == null)
                return new NodoAVL(valor);

            if (valor.Id < nodo.Valor.Id)
                nodo.Izquierda = Insertar(nodo.Izquierda, valor);
            else if (valor.Id > nodo.Valor.Id)
                nodo.Derecha = Insertar(nodo.Derecha, valor);
            else
                return nodo;

            nodo.Altura = 1 + Math.Max(ObtenerAltura(nodo.Izquierda), ObtenerAltura(nodo.Derecha));
            int balance = ObtenerBalance(nodo);

            if (balance > 1 && valor.Id < nodo.Izquierda!.Valor.Id)
                return RotarDerecha(nodo);

            if (balance < -1 && valor.Id > nodo.Derecha!.Valor.Id)
                return RotarIzquierda(nodo);

            if (balance > 1 && valor.Id > nodo.Izquierda!.Valor.Id)
            {
                nodo.Izquierda = RotarIzquierda(nodo.Izquierda);
                return RotarDerecha(nodo);
            }

            if (balance < -1 && valor.Id < nodo.Derecha!.Valor.Id)
            {
                nodo.Derecha = RotarDerecha(nodo.Derecha);
                return RotarIzquierda(nodo);
            }

            return nodo;
        }

        public void RecorridoInOrden()
        {
            RecorridoInOrden(raiz);
        }

        private void RecorridoInOrden(NodoAVL? nodo)
        {
            if (nodo != null)
            {
                RecorridoInOrden(nodo.Izquierda);
                Console.WriteLine(nodo.Valor);
                RecorridoInOrden(nodo.Derecha);
            }
        }

        public void RecorridoPreOrden()
        {
            RecorridoPreOrden(raiz);
        }

        private void RecorridoPreOrden(NodoAVL? nodo)
        {
            if (nodo != null)
            {
                Console.WriteLine(nodo.Valor);
                RecorridoPreOrden(nodo.Izquierda);
                RecorridoPreOrden(nodo.Derecha);
            }
        }

        public void RecorridoPostOrden()
        {
            RecorridoPostOrden(raiz);
        }

        private void RecorridoPostOrden(NodoAVL? nodo)
        {
            if (nodo != null)
            {
                RecorridoPostOrden(nodo.Izquierda);
                RecorridoPostOrden(nodo.Derecha);
                Console.WriteLine(nodo.Valor);
            }
        }

        // ✅ NUEVOS MÉTODOS PARA INTERFAZ
        public List<Repuesto> ObtenerInOrden()
        {
            List<Repuesto> lista = new List<Repuesto>();
            LlenarInOrden(raiz, lista);
            return lista;
        }

        private void LlenarInOrden(NodoAVL? nodo, List<Repuesto> lista)
        {
            if (nodo != null)
            {
                LlenarInOrden(nodo.Izquierda, lista);
                lista.Add(nodo.Valor);
                LlenarInOrden(nodo.Derecha, lista);
            }
        }

        public List<Repuesto> ObtenerPreOrden()
        {
            List<Repuesto> lista = new List<Repuesto>();
            LlenarPreOrden(raiz, lista);
            return lista;
        }

        private void LlenarPreOrden(NodoAVL? nodo, List<Repuesto> lista)
        {
            if (nodo != null)
            {
                lista.Add(nodo.Valor);
                LlenarPreOrden(nodo.Izquierda, lista);
                LlenarPreOrden(nodo.Derecha, lista);
            }
        }

        public List<Repuesto> ObtenerPostOrden()
        {
            List<Repuesto> lista = new List<Repuesto>();
            LlenarPostOrden(raiz, lista);
            return lista;
        }

        public NodoAVL? BuscarNodoPorId(int id)
        {
            return BuscarNodoPorId(raiz, id);
        }

        private NodoAVL? BuscarNodoPorId(NodoAVL? nodo, int id)
        {
            if (nodo == null)
                return null;

            if (id == nodo.Valor.Id)
                return nodo;
            else if (id < nodo.Valor.Id)
                return BuscarNodoPorId(nodo.Izquierda, id);
            else
                return BuscarNodoPorId(nodo.Derecha, id);
        }
        private void LlenarPostOrden(NodoAVL? nodo, List<Repuesto> lista)
        {
            if (nodo != null)
            {
                LlenarPostOrden(nodo.Izquierda, lista);
                LlenarPostOrden(nodo.Derecha, lista);
                lista.Add(nodo.Valor);
            }
        }

        public string GenerarNodosDot()
        {
            return GenerarNodosDot(raiz);
        }

        private string GenerarNodosDot(NodoAVL? nodo)
        {
            string resultado = "";
            if (nodo != null)
            {
                resultado += $"nodo{nodo.Valor.Id} [label=\"{nodo.Valor.Nombre}\\n{nodo.Valor.Detalles}\\nQ{nodo.Valor.Costo}\"];\n";
                if (nodo.Izquierda != null)
                {
                    resultado += $"nodo{nodo.Valor.Id} -> nodo{nodo.Izquierda.Valor.Id};\n";
                    resultado += GenerarNodosDot(nodo.Izquierda);
                }
                if (nodo.Derecha != null)
                {
                    resultado += $"nodo{nodo.Valor.Id} -> nodo{nodo.Derecha.Valor.Id};\n";
                    resultado += GenerarNodosDot(nodo.Derecha);
                }
            }
            return resultado;
        }       
    }
}
