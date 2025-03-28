# Manual Técnico - AutoGest Pro

## Descripción General
**AutoGest Pro** es una aplicación desarrollada en C# utilizando GTK# para la interfaz gráfica. El sistema permite la gestión de usuarios, vehículos, servicios, repuestos y facturas en un taller de reparación de vehículos. Implementa estructuras de datos personalizadas como lista simple, lista doblemente enlazada, árbol AVL, árbol binario y árbol B de orden 5.

---

## Estructuras de Datos
- **ListaSimple:** para usuarios.
- **ListaDoblementeEnlazada:** para vehículos.
- **AVL:** para repuestos.
- **Árbol Binario:** para servicios.
- **Árbol B:** para facturas.

---

## Módulos del Proyecto

### 1. Carga Masiva (JSON)
Lee archivos JSON para cargar:
- usuarios
- vehículos
- repuestos

### 2. Gestión de Entidades
Visualización y edición de:
- Usuarios (tabla editable)
- Vehículos (tabla editable)

### 3. Repuestos
- Visualización con selección de recorrido: PreOrden, InOrden y PostOrden.
- Edición directa desde tabla.

### 4. Servicios
- Selección de usuario y vehículo.
- Selección de repuestos y detalles.
- Ingreso manual del ID.
- Almacenado en árbol binario.
- Factura generada automáticamente al crear un servicio.

### 5. Facturas
- Factura generada desde servicio.
- Vista previa de factura generada.
- Visualización y cancelación de facturas.

### 6. Control de Logueo
- Registro de entrada/salida por usuario.
- Exportación en formato JSON.

### 7. Reportes
- Visualización con Graphviz:
  - Usuarios (lista simple)
  - Vehículos (lista doble)
  - Repuestos (AVL)
  - Servicios (árbol binario)
  - Facturas (árbol B)

---

## Estructura del Proyecto

```
AutoGestPro/
│
├── Core/
│   ├── EstructuraDatos.cs
│   ├── ListaSimple.cs
│   ├── ListaDoblementeEnlazada.cs
│   ├── ArbolAVL.cs
│   ├── ArbolBinario.cs
│   └── ArbolB.cs
│
├── Entidades/
│   ├── Usuario.cs
│   ├── Vehiculo.cs
│   ├── Repuesto.cs
│   ├── Servicio.cs
│   └── Factura.cs
│
├── Interfaces/
│   ├── LoginWindow.cs
│   ├── MenuAdmin.cs
│   ├── MenuUsuario.cs
│   ├── UsuariosTablaWindow.cs
│   ├── VehiculosTablaWindow.cs
│   ├── RepuestosTablaWindow.cs
│   ├── GenerarServicioWindow.cs
│   ├── FacturaWindow.cs
│   └── ServiciosTablaWindow.cs
│
├── Reportes/
│   ├── GenerarReporteUsuarios.cs
│   ├── GenerarReporteVehiculos.cs
│   ├── GenerarReporteRepuestos.cs
│   ├── GenerarReporteServicios.cs
│   └── GenerarReporteFacturas.cs
│
├── JSON/
│   ├── usuarios.json
│   ├── vehiculos.json
│   └── repuestos.json
│
└── Program.cs
```

---

## Requisitos
- .NET 6 o superior
- GTK#
- Graphviz

---

## Consideraciones Finales
- El árbol AVL, binario y B implementan recorridos personalizados para visualización.
- El ID del servicio se ingresa manualmente y se valida contra duplicados.
- Todos los reportes se generan en la carpeta `/Reportes` en formato `.dot` y `.png`.

