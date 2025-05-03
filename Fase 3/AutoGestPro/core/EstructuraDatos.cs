namespace AutoGestPro.Core
{
    using AutoGestPro.Estructuras;
    using AutoGestPro.Estructuras.ListaSimple;
    using AutoGestPro.Estructuras.ListaDoblementeEnlazada;
    using AutoGestPro.Estructuras.ArbolAVL;
    using AutoGestPro.Entidades;
    using AutoGestPro.Estructuras.Grafo;
    using System;
    using System.Collections.Generic;
    using AutoGestPro.Estructuras.Blockchain; // Ajusta esto si el namespace es diferente

    public class EstructuraDatos
    {
        public Blockchain Usuarios { get; private set; }
        public ListaDoblementeEnlazada Vehiculos { get; private set; }
        public ArbolAVL RepuestosAVL { get; private set; }
        public ArbolBinarioBusqueda Servicios { get; private set; }
        public BTree Facturas { get; private set; }
        public List<Sesion> Sesiones { get; set; } = new();
        public string UsuarioActual { get; set; } = "";

        public required GrafoRelacion RelacionVehiculoRepuesto { get; set; }

        public EstructuraDatos()
        {
            Usuarios = new Blockchain();
            Vehiculos = new ListaDoblementeEnlazada();
            RepuestosAVL = new ArbolAVL();
            Servicios = new ArbolBinarioBusqueda();
            Facturas = new BTree();
            // RelacionVehiculoRepuesto = new GrafoRelacion();
        }

        public int ObtenerIdUsuarioActual()
        {
            var usuario = Usuarios.Buscar(u => u.Correo.Equals(UsuarioActual, StringComparison.OrdinalIgnoreCase));
            return usuario != null ? usuario.Id : -1;
        }
    }
}
