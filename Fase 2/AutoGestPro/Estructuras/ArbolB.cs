using System;
using System.Collections.Generic;
using System.IO;
using AutoGestPro.Estructuras;
using AutoGestPro.Estructuras.ListaSimple;
using AutoGestPro.Estructuras.ListaDoblementeEnlazada;
using AutoGestPro.Entidades;

namespace AutoGestPro.Estructuras
{
    public class BTreeNode
    {
        public List<Factura> Keys = new();
        public List<BTreeNode> Children = new();
        public bool Leaf = true;

        public override string ToString()
        {
            return string.Join(" | ", Keys.ConvertAll(f => $"ID:{f.Id}"));
        }
    }

    public class BTree
    {
        private BTreeNode root;
        private readonly int T = 3; // Orden 5 → T = ceil(5/2) = 3

        public BTree()
        {
            root = new BTreeNode();
        }

        // -------------------- INSERCIÓN ---------------------
        public void Insertar(Factura factura)
        {
            if (Buscar(factura.Id) != null)
            {
                Console.WriteLine($"[ERROR] Factura duplicada con ID: {factura.Id}");
                return;
            }

            if (root.Keys.Count == 2 * T - 1)
            {
                var nuevaRaiz = new BTreeNode { Leaf = false };
                nuevaRaiz.Children.Add(root);
                DividirHijo(nuevaRaiz, 0, root);
                root = nuevaRaiz;
            }

            InsertarNoLleno(root, factura);
        }

        private void InsertarNoLleno(BTreeNode nodo, Factura factura)
        {
            int i = nodo.Keys.Count - 1;

            if (nodo.Leaf)
            {
                while (i >= 0 && factura.Id < nodo.Keys[i].Id)
                    i--;
                nodo.Keys.Insert(i + 1, factura);
            }
            else
            {
                while (i >= 0 && factura.Id < nodo.Keys[i].Id)
                    i--;
                i++;

                if (nodo.Children[i].Keys.Count == 2 * T - 1)
                {
                    DividirHijo(nodo, i, nodo.Children[i]);
                    if (factura.Id > nodo.Keys[i].Id)
                        i++;
                }
                InsertarNoLleno(nodo.Children[i], factura);
            }
        }

        private void DividirHijo(BTreeNode padre, int i, BTreeNode hijo)
        {
            var nuevo = new BTreeNode { Leaf = hijo.Leaf };
            int mid = T - 1;

            padre.Keys.Insert(i, hijo.Keys[mid]);
            padre.Children.Insert(i + 1, nuevo);

            nuevo.Keys.AddRange(hijo.Keys.GetRange(mid + 1, T - 1));
            hijo.Keys.RemoveRange(mid, T);

            if (!hijo.Leaf)
            {
                nuevo.Children.AddRange(hijo.Children.GetRange(mid + 1, T));
                hijo.Children.RemoveRange(mid + 1, T);
            }
        }

        // -------------------- BÚSQUEDA ---------------------
        public Factura Buscar(int id)
        {
            return BuscarRecursivo(root, id);
        }

        private Factura BuscarRecursivo(BTreeNode nodo, int id)
        {
            int i = 0;
            while (i < nodo.Keys.Count && id > nodo.Keys[i].Id)
                i++;

            if (i < nodo.Keys.Count && nodo.Keys[i].Id == id)
                return nodo.Keys[i];

            if (nodo.Leaf)
                return null;

            return BuscarRecursivo(nodo.Children[i], id);
        }

        // -------------------- RECORRIDO E IMPRESIÓN ---------------------
        public void Imprimir()
        {
            Console.WriteLine("Facturas en el árbol B:");
            ImprimirRecursivo(root, 0);
        }

        private void ImprimirRecursivo(BTreeNode nodo, int nivel)
        {
            if (nodo == null) return;

            string indent = new string(' ', nivel * 4);
            foreach (var key in nodo.Keys)
                Console.WriteLine($"{indent}ID: {key.Id}, Servicio: {key.IdServicio}, Total: Q{key.Total}");

            foreach (var child in nodo.Children)
                ImprimirRecursivo(child, nivel + 1);
        }

        // -------------------- EXPORTACIÓN GRAPHVIZ ---------------------
        public void ExportarGraphviz(string rutaArchivo)
        {
            using var writer = new StreamWriter(rutaArchivo);
            writer.WriteLine("digraph BTree {");
            writer.WriteLine("node [shape=record];");
            ExportarNodoGraphviz(root, writer);
            writer.WriteLine("}");
        }

        private void ExportarNodoGraphviz(BTreeNode nodo, StreamWriter writer)
        {
            if (nodo == null) return;

            string nodeId = "N" + nodo.GetHashCode();
            
            // Formato extendido para cada factura
            string label = string.Join(" | ", nodo.Keys.ConvertAll(k => $"ID:{k.Id}\\nServicio:{k.IdServicio}\\nTotal:Q{k.Total}"));
            
            writer.WriteLine($"{nodeId} [label=\"{label}\", shape=record, style=filled, fillcolor=lightblue];");

            for (int i = 0; i < nodo.Children.Count; i++)
            {
                string childId = "N" + nodo.Children[i].GetHashCode();
                writer.WriteLine($"{nodeId} -> {childId};");
                ExportarNodoGraphviz(nodo.Children[i], writer);
            }
        }

        // -------------------- LISTADO DE FACTURAS ---------------------
        public List<Factura> ObtenerTodas()
        {
            List<Factura> lista = new();
            ObtenerTodasRecursivo(root, lista);
            return lista;
        }

        private void ObtenerTodasRecursivo(BTreeNode nodo, List<Factura> lista)
        {
            if (nodo == null) return;

            foreach (var f in nodo.Keys)
                lista.Add(f);

            foreach (var child in nodo.Children)
                ObtenerTodasRecursivo(child, lista);
        }

        public int GenerarNuevoId()
        {
            return MaximoId(root) + 1;
        }

        private int MaximoId(BTreeNode? node)
        {
            if (node == null) return 0;

            int max = node.Keys.Count > 0 ? node.Keys.Max(f => f.Id) : 0;

            foreach (var child in node.Children)
            {
                int maxChild = MaximoId(child);
                if (maxChild > max)
                    max = maxChild;
            }

            return max;
        }

        public List<Factura> ListarTodo()
        {
            return ObtenerTodas();
        }

        public void Eliminar(int id)
        {
            EliminarRecursivo(root, id);
        }

        private void EliminarRecursivo(BTreeNode nodo, int id)
        {
            if (nodo == null) return;

            // Buscar y eliminar si la factura está en el nodo actual
            for (int i = 0; i < nodo.Keys.Count; i++)
            {
                if (nodo.Keys[i].Id == id)
                {
                    nodo.Keys.RemoveAt(i);
                    return;
                }
            }

            // Buscar en los hijos si no se encuentra en el nodo actual
            foreach (var child in nodo.Children)
                EliminarRecursivo(child, id);
        }
    }
}
