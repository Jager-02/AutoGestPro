using System;

namespace AutoGestPro.DataStructures.ListaCircular
{
    public unsafe struct Node
    {
        public int Id;
        public fixed char RepuestoName[50];  // Nombre del repuesto
        public fixed char Detalles[100];       // Detalles del repuesto
        public fixed char Costo[20];           // Costo, en formato string
        public Node* Next;

        public Node(int id, string repuestoName, string detalles, string costo)
        {
            Id = id;
            Next = null;

            // Copiar el nombre del repuesto (máximo 50 caracteres)
            fixed (char* ptr = RepuestoName)
            {
                var destSpan = new Span<char>(ptr, 50);
                var sourceSpan = repuestoName.AsSpan();
                if (sourceSpan.Length > 50)
                    sourceSpan = sourceSpan.Slice(0, 50);
                sourceSpan.CopyTo(destSpan);
            }

            // Copiar los detalles (máximo 100 caracteres)
            fixed (char* ptr = Detalles)
            {
                var destSpan = new Span<char>(ptr, 100);
                var sourceSpan = detalles.AsSpan();
                if (sourceSpan.Length > 100)
                    sourceSpan = sourceSpan.Slice(0, 100);
                sourceSpan.CopyTo(destSpan);
            }

            // Copiar el costo (máximo 20 caracteres)
            fixed (char* ptr = Costo)
            {
                var destSpan = new Span<char>(ptr, 20);
                var sourceSpan = costo.AsSpan();
                if (sourceSpan.Length > 20)
                    sourceSpan = sourceSpan.Slice(0, 20);
                sourceSpan.CopyTo(destSpan);
            }
        }

        public override string ToString()
        {
            fixed (char* ptrRepuesto = RepuestoName, ptrDetalles = Detalles, ptrCosto = Costo)
            {
                return $"ID: {Id}, Repuesto: {new string(ptrRepuesto)}, Detalles: {new string(ptrDetalles)}, Costo: Q{new string(ptrCosto)}";
            }
        }
    }
}
