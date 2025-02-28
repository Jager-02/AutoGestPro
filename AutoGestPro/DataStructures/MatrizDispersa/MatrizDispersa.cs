using System;
using System.Runtime.InteropServices;

namespace AutoGestPro.DataStructures.MatrizDispersa
{
    /// <summary>
    /// Matriz dispersa que asocia:
    ///  - Fila:   ID del vehículo
    ///  - Columna: ID del repuesto
    ///  - Celda:  texto del servicio (almacenado en 'nombre')
    /// </summary>
    public unsafe class MatrizDispersa
    {
        public int capa;
        public ListaEncabezado filas;    // Fila -> ID Vehículo
        public ListaEncabezado columnas; // Columna -> ID Repuesto

        public MatrizDispersa(int capa)
        {
            this.capa = capa;
            filas = new ListaEncabezado("Fila");
            columnas = new ListaEncabezado("Columna");
        }

        /// <summary>
        /// Inserta un nodo interno en la celda (pos_x, pos_y) con el texto 'name'.
        /// </summary>
        public void insert(int pos_x, int pos_y, string name)
        {
            // Reservamos memoria para el nodo interno
            NodeInterno* nuevo = (NodeInterno*)Marshal.AllocHGlobal(sizeof(NodeInterno));

            // Inicializamos sus campos
            nuevo->id = 0;  // si deseas asignar un ID real, hazlo
            nuevo->coordenadaX = pos_x;
            nuevo->coordenadaY = pos_y;
            nuevo->arriba = null;
            nuevo->abajo = null;
            nuevo->derecha = null;
            nuevo->izquierda = null;

            // Limpiar el buffer 'nombre'
            for (int i = 0; i < 100; i++)
                nuevo->nombre[i] = '\0';

            // Copiar 'name' a 'nombre'
            var sourceSpan = name.AsSpan();
            int length = Math.Min(sourceSpan.Length, 100);
            for (int i = 0; i < length; i++)
            {
                nuevo->nombre[i] = sourceSpan[i];
            }

            // Verificar/crear encabezados de fila/columna
            NodeEncabezado* nodoX = filas.getEncabezado(pos_x);
            if (nodoX == null)
            {
                filas.insertar_nodoEncabezado(pos_x);
                nodoX = filas.getEncabezado(pos_x);
            }

            NodeEncabezado* nodoY = columnas.getEncabezado(pos_y);
            if (nodoY == null)
            {
                columnas.insertar_nodoEncabezado(pos_y);
                nodoY = columnas.getEncabezado(pos_y);
            }

            // Insertar en la fila
            if (nodoX->acceso == null)
            {
                nodoX->acceso = nuevo;
            }
            else
            {
                NodeInterno* tmp = nodoX->acceso;
                while (true)
                {
                    if (nuevo->coordenadaY < tmp->coordenadaY)
                    {
                        // Insertar antes
                        nuevo->derecha = tmp;
                        nuevo->izquierda = tmp->izquierda;
                        if (tmp->izquierda != null)
                            tmp->izquierda->derecha = nuevo;
                        tmp->izquierda = nuevo;
                        break;
                    }
                    else if (nuevo->coordenadaX == tmp->coordenadaX && nuevo->coordenadaY == tmp->coordenadaY)
                    {
                        // Celda ya ocupada, se podría concatenar
                        break;
                    }
                    else
                    {
                        if (tmp->derecha == null)
                        {
                            tmp->derecha = nuevo;
                            nuevo->izquierda = tmp;
                            break;
                        }
                        tmp = tmp->derecha;
                    }
                }
            }

            // Insertar en la columna
            if (nodoY->acceso == null)
            {
                nodoY->acceso = nuevo;
            }
            else
            {
                NodeInterno* tmp2 = nodoY->acceso;
                while (true)
                {
                    if (nuevo->coordenadaX < tmp2->coordenadaX)
                    {
                        // Insertar antes
                        nuevo->abajo = tmp2;
                        nuevo->arriba = tmp2->arriba;
                        if (tmp2->arriba != null)
                            tmp2->arriba->abajo = nuevo;
                        tmp2->arriba = nuevo;
                        break;
                    }
                    else if (nuevo->coordenadaX == tmp2->coordenadaX && nuevo->coordenadaY == tmp2->coordenadaY)
                    {
                        // Celda ya ocupada
                        break;
                    }
                    else
                    {
                        if (tmp2->abajo == null)
                        {
                            tmp2->abajo = nuevo;
                            nuevo->arriba = tmp2;
                            break;
                        }
                        tmp2 = tmp2->abajo;
                    }
                }
            }
        }

        /// <summary>
        /// Muestra la matriz en consola.
        /// </summary>
        public void mostrar()
        {
            // Encabezados de columna
            NodeEncabezado* col = columnas.primero;
            Console.Write("\t");
            while (col != null)
            {
                Console.Write($"{col->id}\t");
                col = col->siguiente;
            }
            Console.WriteLine();

            // Recorremos filas
            NodeEncabezado* row = filas.primero;
            while (row != null)
            {
                Console.Write($"{row->id}\t");
                NodeInterno* interno = row->acceso;

                col = columnas.primero;
                while (col != null)
                {
                    if (interno != null && interno->coordenadaY == col->id)
                    {
                        // Leer el buffer 'nombre'
                        char* ptr = interno->nombre;
                        string contenido = new string(ptr).TrimEnd('\0');
                        Console.Write($"{contenido}\t");
                        interno = interno->derecha;
                    }
                    else
                    {
                        Console.Write("0\t");
                    }
                    col = col->siguiente;
                }
                Console.WriteLine();
                row = row->siguiente;
            }
        }

        /// <summary>
        /// Destructor que libera la memoria de filas y columnas.
        /// </summary>
        ~MatrizDispersa()
        {
            // Liberar filas
            NodeEncabezado* row = filas.primero;
            while (row != null)
            {
                NodeInterno* interno = row->acceso;
                while (interno != null)
                {
                    NodeInterno* tmp = interno;
                    interno = interno->derecha;
                    Marshal.FreeHGlobal((IntPtr)tmp);
                }
                NodeEncabezado* tmpRow = row;
                row = row->siguiente;
                Marshal.FreeHGlobal((IntPtr)tmpRow);
            }

            // Liberar columnas
            NodeEncabezado* col = columnas.primero;
            while (col != null)
            {
                NodeInterno* interno = col->acceso;
                while (interno != null)
                {
                    NodeInterno* tmp = interno;
                    interno = interno->abajo;
                    Marshal.FreeHGlobal((IntPtr)tmp);
                }
                NodeEncabezado* tmpCol = col;
                col = col->siguiente;
                Marshal.FreeHGlobal((IntPtr)tmpCol);
            }
        }
    }
}