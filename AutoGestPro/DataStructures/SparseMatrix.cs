using AutoGestPro.Models;
using System.Collections.Generic;

namespace AutoGestPro.DataStructures
{
    public class SparseMatrix
    {
        // Se utiliza un diccionario de diccionarios para representar la matriz dispersa.
        // La clave externa es el Id del Vehículo y la interna el Id del Repuesto.
        private Dictionary<int, Dictionary<int, BitacoraEntry>> matrix;

        public SparseMatrix()
        {
            matrix = new Dictionary<int, Dictionary<int, BitacoraEntry>>();
        }

        public void AddEntry(BitacoraEntry entry)
        {
            if (!matrix.ContainsKey(entry.IdVehiculo))
            {
                matrix[entry.IdVehiculo] = new Dictionary<int, BitacoraEntry>();
            }
            matrix[entry.IdVehiculo][entry.IdRepuesto] = entry;
        }

        public BitacoraEntry GetEntry(int idVehiculo, int idRepuesto)
        {
            if (matrix.ContainsKey(idVehiculo) && matrix[idVehiculo].ContainsKey(idRepuesto))
            {
                return matrix[idVehiculo][idRepuesto];
            }
            return null;
        }

        // Métodos adicionales podrían incluir la generación de reportes visuales.
    }
}
