# Manual de Usuario - AutoGest Pro

## Descripción General
**AutoGest Pro** es una aplicación de escritorio que permite gestionar talleres de reparación vehicular. Incluye funcionalidades para registrar usuarios, vehículos, repuestos, servicios realizados y facturas generadas, todo desde una interfaz sencilla y amigable.

---

## Requisitos para Ejecutar
- Tener instalado .NET 6 o superior
- Tener instalado Graphviz
- Ejecutar desde Visual Studio Code o terminal compatible

---

## Ingreso al Sistema
### Usuario Administrador
- Correo: `admin@usac.com`
- Contraseña: `admin123`

### Usuario Estándar
- Usar el correo y contraseña cargados desde el archivo `usuarios.json`

---

## Módulos del Menú Administrador

### 1. Cargas Masivas
Permite importar:
- Usuarios
- Vehículos
- Repuestos

Archivos ubicados en la carpeta `/JSON`.

### 2. Gestión de Entidades
Permite:
- Visualizar y editar usuarios
- Visualizar y editar vehículos

### 3. Repuestos
- Visualización de repuestos con recorrido: PreOrden, InOrden, PostOrden.
- Edición de repuestos seleccionando desde la tabla.

### 4. Generar Servicios
- Seleccionar usuario, luego vehículo.
- Marcar repuestos utilizados.
- Escribir detalles del servicio.
- Ingresar manualmente un ID único para el servicio.
- Al generar el servicio, se crea automáticamente la factura.

### 5. Control de Logueo
- Registro automático al ingresar/salir del sistema.
- Exportación de las sesiones en formato JSON.

### 6. Generar Reportes
Genera reportes visuales (PNG) para:
- Usuarios
- Vehículos
- Repuestos
- Servicios
- Facturas

Ubicados en la carpeta `/Reportes`.

### 7. Salir
- Regresa a la pantalla de Login

---

## Módulo de Usuario

### Funciones Disponibles:

#### 1. Insertar Vehículo
- Ingresa marca, modelo y placa del vehículo
- Se vincula al usuario actual

#### 2. Visualización de Servicios
- Permite elegir recorrido: PreOrden, InOrden, PostOrden
- Muestra servicios del usuario actual

#### 3. Visualización de Facturas
- Muestra todas las facturas vinculadas a sus servicios

#### 4. Cancelar Facturas
- Selecciona una factura existente y elimina del sistema

---

## Recomendaciones
- Verifica que los archivos JSON estén correctamente estructurados
- Siempre ingresar un ID único al crear un servicio
- Para ver los reportes visuales, asegúrate que Graphviz esté instalado

---

## Soporte
Para dudas o errores, comunicarse con el equipo de desarrollo o revisar la documentación técnica.

