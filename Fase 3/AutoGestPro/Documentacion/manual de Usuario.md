# Manual de Usuario - AutoGestPro (Fase 3)

## Índice
1. [Introducción](#introducción)
2. [Requisitos del Sistema](#requisitos-del-sistema)
3. [Inicio de Sesión](#inicio-de-sesión)
4. [Menú Principal del Administrador](#menú-principal-del-administrador)
5. [Funciones Principales](#funciones-principales)
    - [Cargas Masivas](#cargas-masivas)
    - [Gestión de Entidades](#gestión-de-entidades)
    - [Actualización de Repuestos](#actualización-de-repuestos)
    - [Visualización de Datos](#visualización-de-datos)
    - [Generación de Servicios](#generación-de-servicios)
    - [Control de Logueo](#control-de-logueo)
    - [Generación de Reportes](#generación-de-reportes)
6. [Módulo de Usuario](#módulo-de-usuario)
    - [Insertar Vehículo](#insertar-vehículo)
    - [Visualización de Servicios](#visualización-de-servicios)
    - [Visualización y Cancelación de Facturas](#visualización-y-cancelación-de-facturas)
7. [Nuevas Funcionalidades - Fase 3](#nuevas-funcionalidades---fase-3)
8. [Soporte](#soporte)

---

## Introducción
Este manual tiene como objetivo orientar al usuario final en el uso del sistema **AutoGestPro**, un software de gestión para talleres de reparación de vehículos que permite el manejo de usuarios, vehículos, repuestos, servicios y facturas. La Fase 3 incluye mejoras de seguridad, auditoría y visualización de relaciones entre datos.

## Requisitos del Sistema
- Sistema Operativo: Linux (recomendado), también compatible con Windows
- .NET SDK 8.0 o superior
- Editor compatible con C# (.NET), como Visual Studio Code
- Permisos de escritura en la carpeta `/Reportes`

## Inicio de Sesión
1. Abrir la aplicación.
2. Ingresar el **correo** y la **contraseña**.
3. Presionar el botón **Iniciar Sesión**.

### Usuarios válidos
- Administrador: `admin@usac.com` / `admin123`
- Usuarios registrados a través de carga masiva

## Menú Principal del Administrador
Tras iniciar sesión como administrador, se desplegará un menú con las siguientes opciones:

- Cargas Masivas
- Gestión de Entidades
- Actualización de Repuestos
- Visualización de Repuestos
- Generar Servicios
- Control de Logueo
- Generar Reportes
- Salir

## Funciones Principales

### Cargas Masivas
Permite cargar usuarios, vehículos y repuestos desde archivos JSON válidos.

### Gestión de Entidades
Permite visualizar usuarios y vehículos en tablas. Cada entrada puede editarse mediante botones disponibles en la interfaz.

### Actualización de Repuestos
Permite seleccionar un repuesto existente y modificar sus datos.

### Visualización de Datos
El sistema permite ver tablas de:
- Repuestos (con recorridos AVL)
- Usuarios
- Vehículos
- Servicios
- Facturas

### Generación de Servicios
Permite:
- Asociar un vehículo y usuario
- Seleccionar repuestos
- Generar una factura automáticamente

### Control de Logueo
Visualiza en forma de bitácora el historial de accesos al sistema.

### Generación de Reportes
Genera archivos visuales (`.png`) mediante Graphviz con la estructura actual de:
- Usuarios
- Vehículos
- Repuestos (AVL)
- Servicios
- Facturas (Árbol B)

## Módulo de Usuario
Tras iniciar sesión como usuario, podrá acceder a:

### Insertar Vehículo
Permite ingresar uno o más vehículos con sus datos asociados.

### Visualización de Servicios
Muestra un recorrido del árbol binario de servicios propios.

### Visualización y Cancelación de Facturas
Permite al usuario revisar sus facturas y cancelar aquellas aún válidas (que no hayan sido utilizadas en reportes).

## Nuevas Funcionalidades - Fase 3
- **Blockchain de Usuarios:** Los usuarios ya no se almacenan como lista simple, sino en una blockchain segura e inmutable.
- **Verificación de inicio de sesión:** Se realiza validación directamente desde la blockchain.
- **Eliminación de Edición de Usuarios:** Por seguridad, los datos no pueden ser modificados una vez ingresados.
- **Auditoría:** Se ha fortalecido el control de logueo y el historial de servicios.
- **Visualización con Grafos:** Se implementarán relaciones visuales con Graphviz.

## Soporte
Para soporte técnico, contactar a:
- **Desarrollador:** 3011167840101@ingenieria.usac.edu.gt
- **Documentación técnica:** Ver archivo `ManualTecnico.md`

