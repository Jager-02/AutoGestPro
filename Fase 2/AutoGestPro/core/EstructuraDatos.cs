namespace AutoGestPro.Core
{
    using AutoGestPro.Estructuras;
    using AutoGestPro.Estructuras.ListaSimple;
    using AutoGestPro.Estructuras.ListaDoblementeEnlazada;
    using AutoGestPro.Entidades;

    public class EstructuraDatos
    {
        public ListaSimple<Usuario> Usuarios { get; private set; }
        public ListaDoblementeEnlazada Vehiculos { get; private set; }
        public ArbolAVL RepuestosAVL { get; private set; }
        public ArbolBinarioBusqueda Servicios { get; private set; }
        public BTree Facturas { get; private set; }

        public EstructuraDatos()
        {
            Usuarios = new ListaSimple<Usuario>();
            Vehiculos = new ListaDoblementeEnlazada();
            RepuestosAVL = new ArbolAVL();
            Servicios = new ArbolBinarioBusqueda();
            Facturas = new BTree();
        }
    }
}
