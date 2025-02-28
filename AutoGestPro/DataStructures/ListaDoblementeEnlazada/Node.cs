using System;

namespace AutoGestPro.DataStructures.ListaDoblementeEnlazada
{
    public unsafe struct Node
    {
        public int Id;
        public int Id_Usuario;
        public fixed char Marca[20];
        public fixed char Modelo[5];
        public fixed char Placa[10];
        public Node* Next;
        public Node* Prev;

        public Node(int id, int idUsuario, string marca, int modelo, string placa)
        {
            Id = id;
            Id_Usuario = idUsuario;
            Next = null;
            Prev = null;

            // Copiar "Marca" (máximo 20 caracteres)
            fixed (char* m = Marca)
            {
                var destSpan = new Span<char>(m, 20);
                var sourceSpan = marca.AsSpan();
                if (sourceSpan.Length > 20)
                    sourceSpan = sourceSpan.Slice(0, 20);
                sourceSpan.CopyTo(destSpan);
            }

            // Convertir modelo a string y copiarlo (máximo 5 caracteres)
            string modeloStr = modelo.ToString();
            fixed (char* mod = Modelo)
            {
                var destSpan = new Span<char>(mod, 5);
                var sourceSpan = modeloStr.AsSpan();
                if (sourceSpan.Length > 5)
                    sourceSpan = sourceSpan.Slice(0, 5);
                sourceSpan.CopyTo(destSpan);
            }

            // Copiar "Placa" (máximo 10 caracteres)
            fixed (char* p = Placa)
            {
                var destSpan = new Span<char>(p, 10);
                var sourceSpan = placa.AsSpan();
                if (sourceSpan.Length > 10)
                    sourceSpan = sourceSpan.Slice(0, 10);
                sourceSpan.CopyTo(destSpan);
            }
        }

        public override string ToString()
        {
            fixed (char* m = Marca, mod = Modelo, p = Placa)
            {
                string marcaStr = new string(m).TrimEnd('\0');
                string modeloStr = new string(mod).TrimEnd('\0');
                string placaStr = new string(p).TrimEnd('\0');
                return $"ID: {Id}, ID_Usuario: {Id_Usuario}, Marca: {marcaStr}, Modelo: {modeloStr}, Placa: {placaStr}";
            }
        }
    }
}
