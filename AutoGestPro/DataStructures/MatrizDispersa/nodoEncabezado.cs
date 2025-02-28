namespace AutoGestPro.DataStructures.MatrizDispersa
{
    /// <summary>
    /// Nodo de encabezado (fila o columna).
    /// </summary>
    public unsafe struct NodeEncabezado
    {
        public int id;
        public NodeEncabezado* siguiente;
        public NodeEncabezado* anterior;
        public NodeInterno* acceso;  // Apunta al primer nodo interno de esta fila/columna
    }
}