using System;

namespace AutoGestPro.DataStructures.MatrizDispersa
{
    /// <summary>
    /// Representa un nodo interno de la matriz dispersa.
    /// En lugar de un 'string nombre', usamos 'fixed char nombre[100]' para evitar tipos administrados.
    /// </summary>
    public unsafe struct NodeInterno
    {
        public int id;                 // Se puede usar para algún identificador numérico
        public fixed char nombre[100]; // Buffer fijo para el texto (máximo 100 caracteres)
        public int coordenadaX;        // Fila (por ejemplo, ID de vehículo)
        public int coordenadaY;        // Columna (por ejemplo, ID de repuesto)

        public NodeInterno* arriba;
        public NodeInterno* abajo;
        public NodeInterno* derecha;
        public NodeInterno* izquierda;

        // (Opcional) Constructor que limpia el buffer y copia un texto.
        // No es estrictamente necesario si se inicializa todo fuera.
    }
}