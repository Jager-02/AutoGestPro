using System;
using AutoGestPro.DataStructures.MatrizDispersa;

namespace AutoGestPro.Business
{
    public class BitacoraManager
    {
        private MatrizDispersa bitacora;

        /// <summary>
        /// Crea una bitácora usando la matriz dispersa con la capa (puedes usar 1, 0, o cualquier valor que necesites).
        /// </summary>
        public BitacoraManager(int capa = 1)
        {
            bitacora = new MatrizDispersa(capa);
        }

        /// <summary>
        /// Actualiza la bitácora con un servicio realizado,
        /// relacionando el ID del vehículo (fila), el ID del repuesto (columna)
        /// y un texto que describa el servicio (por ejemplo, "Servicio #5").
        /// </summary>
        /// <param name="vehiculoId">ID del vehículo (fila)</param>
        /// <param name="repuestoId">ID del repuesto (columna)</param>
        /// <param name="servicioId">ID del servicio</param>
        public void ActualizarBitacora(int vehiculoId, int repuestoId, int servicioId)
        {
            // Puedes crear un texto que incluya el ID del servicio
            string textoServicio = $"Servicio {servicioId}";
            
            // Insertamos en la matriz la cadena "Servicio X"
            bitacora.insert(vehiculoId, repuestoId, textoServicio);
            
            Console.WriteLine($"Bitácora actualizada: Vehículo {vehiculoId}, Repuesto {repuestoId}, {textoServicio}");
        }

        /// <summary>
        /// Muestra la bitácora en consola,
        /// imprimiendo la matriz dispersa donde las filas son vehículos,
        /// las columnas son repuestos y cada celda contiene el servicio (o '0' si no existe).
        /// </summary>
        public void MostrarBitacora()
        {
            Console.WriteLine("\n=== Bitácora de Servicios ===");
            bitacora.mostrar();
        }
    }
}
