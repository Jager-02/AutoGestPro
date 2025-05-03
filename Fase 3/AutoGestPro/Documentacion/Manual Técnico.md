# Manual Técnico - AutoGestPro

## Índice
- [Introducción](#introducción)
- [Arquitectura General](#arquitectura-general)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Componentes Principales](#componentes-principales)
  - [Entidades](#entidades)
  - [Estructuras de Datos](#estructuras-de-datos)
  - [Interfaces Gráficas](#interfaces-gráficas)
  - [Reportes y Visualizaciones](#reportes-y-visualizaciones)
- [Implementación del Blockchain de Usuarios](#implementación-del-blockchain-de-usuarios)
- [Persistencia y Carga de Datos](#persistencia-y-carga-de-datos)
- [Control de Accesos y Seguridad](#control-de-accesos-y-seguridad)
- [Instrucciones de Ejecución](#instrucciones-de-ejecución)
- [Dependencias](#dependencias)
- [Contactos y Mantenimiento](#contactos-y-mantenimiento)

---

## Introducción

**AutoGestPro** es un sistema de gestión para talleres de reparación de vehículos. Está desarrollado en **C#** y utiliza estructuras de datos personalizadas como listas, árboles, blockchain y grafos para manejar usuarios, vehículos, repuestos, servicios y facturas. Genera reportes visuales usando **Graphviz** y posee una interfaz gráfica creada con **GTK#**.

---

## Arquitectura General

El sistema está organizado modularmente en las siguientes capas:

- **Datos (Entidades):** Clases de usuarios, vehículos, etc.
- **Estructuras:** Implementación de listas, árboles, blockchain y grafos.
- **Core:** Contiene la clase `EstructuraDatos` que centraliza las operaciones.
- **Interfaces:** Ventanas gráficas para cada operación.
- **Reportes:** Generación de archivos `.dot` y `.png` usando Graphviz.
- **JSON:** Contiene archivos de entrada para carga masiva.

---

## Estructura del Proyecto

```plaintext
AutoGestPro/
│
├── Core/
│   └── EstructuraDatos.cs
├── Entidades/
│   ├── Usuario.cs
│   ├── Vehiculo.cs
│   ├── Repuesto.cs
│   ├── Servicio.cs
│   └── Factura.cs
├── Estructuras/
│   ├── ListaSimple/
│   ├── ListaDoblementeEnlazada/
│   ├── Blockchain/
│   ├── ArbolAVL.cs
│   ├── ArbolBinario.cs
│   ├── ArbolB.cs
│   └── GrafoRelacion.cs (futura implementación)
├── Interfaces/
│   └── *.cs (ventanas GTK)
├── Reportes/
│   └── GenerarReporte*.cs
├── JSON/
│   └── *.json
├── Program.cs
└── Fase_2.csproj
```

---

## Componentes Principales

### Entidades

```csharp
class Usuario {
    int Id;
    string Nombre;
    string Correo;
    string Contrasenia;
    string Rol;
}
```

```csharp
class Vehiculo {
    string Placa;
    string Marca;
    string Modelo;
    int Anio;
    string Tipo;
}
```

```csharp
class Repuesto {
    int Id;
    string Nombre;
    string Descripcion;
    double Precio;
    int Cantidad;
}
```

### Estructuras de Datos

- `ListaSimple<T>`
- `ListaDoblementeEnlazada<T>`
- `ArbolAVL`
- `ArbolBinario`
- `ArbolB`
- `Blockchain<Usuario>`

---

### Interfaces Gráficas

Ventanas implementadas con **GTK#**, como:

- `LoginWindow.cs`
- `MenuAdmin.cs`
- `GenerarServicioWindow.cs`
- `FacturasTablaWindow.cs`

---

### Reportes y Visualizaciones

Cada estructura posee una clase que genera archivos `.dot` y luego imágenes `.png`:

- `GenerarReporteUsuarios.cs`
- `GenerarReporteVehiculos.cs`
- `GenerarReporteRepuestos.cs`
- `GenerarReporteServicios.cs`
- `GenerarReporteFacturas.cs`

---

## Implementación del Blockchain de Usuarios

### ¿Por qué Blockchain?

Para asegurar la integridad e inmutabilidad de los registros de usuarios, se reemplazó la lista simple por una **Blockchain**.

### Estructura de un bloque

```csharp
class Block {
    Usuario Usuario;
    string Hash;
    string PreviousHash;
    DateTime Timestamp;
    int Index;
}
```

### Operaciones

- `InsertarUsuario()`: agrega un nuevo bloque
- `Buscar(correo, contraseña)`: se usa para validar login
- `ObtenerTodos()`: retorna los usuarios registrados

---

## Persistencia y Carga de Datos

### Archivos JSON

Ejemplo `usuarios.json`:

```json
[
  {
    "id": 1,
    "nombre": "Laura",
    "correo": "laura@correo.com",
    "contrasenia": "clave123",
    "rol": "usuario"
  }
]
```

### Proceso

- Los archivos son cargados desde `CargasMasivasWindow.cs`
- Cada JSON se deserializa y se insertan los datos en estructuras respectivas
- En el caso de usuarios, se integran directamente a la blockchain

---

## Control de Accesos y Seguridad

- Validación de usuarios directamente desde la blockchain
- Hash SHA256 para proteger contraseñas y bloques
- No se permite la modificación de usuarios
- Control de logueo implementado para auditoría

---

## Instrucciones de Ejecución

### Requisitos

- .NET SDK 8.0+
- Linux (recomendado) o Windows
- GTK# y Graphviz instalados

### Comandos

```bash
cd AutoGestPro
dotnet build
dotnet run
```

### Instalación de Graphviz en Linux

```bash
sudo apt update
sudo apt install graphviz
```

---

## Dependencias

- `System.Text.Json`
- `System.Security.Cryptography`
- `Graphviz`
- `GTK#`
- `System.IO`

---

## Contactos y Mantenimiento

- **Desarrollador:** Equipo AutoGestPro
- **Correo:** 3011167840101@ingenieria.usac.edu.gt
- **Recomendaciones:** Seguir la estructura modular, mantener la documentación y realizar respaldo periódico de reportes y datos.

