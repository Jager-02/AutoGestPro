# Manual de Usuario - AutoGest Pro

## 1. Introducción

AutoGest Pro es un sistema integral de gestión diseñado para talleres de reparación de vehículos. Este software permite administrar de manera eficiente las operaciones diarias, como el registro de vehículos, la gestión de repuestos, la creación de servicios y la facturación.

## 2. Requisitos del Sistema

- **Sistema Operativo:** Linux (distribución libre)
- **Lenguaje de Programación:** C#
- **Librería para interfaces:** GTK
- **Herramienta de reportes:** Graphviz
- **Ejecución:** Se recomienda utilizar un IDE compatible con C# y trabajar en entorno Linux.

## 3. Inicio de Sesión

1. **Pantalla de Login:**  
   Al iniciar el sistema se mostrará la ventana de inicio de sesión, en la cual se deberán ingresar las credenciales.

2. **Credenciales por Defecto:**  
   - **Usuario:** `root@gmail.com`
   - **Contraseña:** `root123`

3. **Acceso:**  
   Si las credenciales son correctas, se mostrará la ventana principal de AutoGest Pro.

## 4. Funcionalidades del Sistema

### 4.1. Carga Masiva
- **Descripción:** Permite al usuario root cargar datos de Usuarios, Vehículos y Repuestos desde archivos en formato JSON.
- **Uso:** Seleccionar la entidad correspondiente y cargar el archivo con la estructura definida en el formato JSON.

### 4.2. Ingreso Manual
- **Descripción:** Permite el ingreso individual de datos para las entidades del sistema.
- **Uso:** A través de formularios específicos, el usuario podrá agregar registros de Usuarios, Vehículos, Repuestos y Servicios.

### 4.3. Gestión de Usuarios
- **Acciones Disponibles:**
  - **Ver Usuario:** Consultar la información de un usuario y sus vehículos asociados.
  - **Editar Usuario:** Modificar datos del usuario (Nombres, Apellidos, Correo) mediante su ID.
  - **Eliminar Usuario:** Borrar un usuario del sistema utilizando su ID.

### 4.4. Generar Servicio y Facturación
- **Generar Servicio:**
  - **Descripción:** Permite crear un servicio de reparación especificando el ID del repuesto, el ID del vehículo, detalles y costo.
  - **Validaciones:** El sistema verificará que tanto el vehículo como el repuesto existan; de lo contrario, mostrará un error.
- **Generación de Factura:**
  - Al generar un servicio se crea automáticamente una factura que se almacena en una pila.
  - **Datos de la Factura:** ID, ID de la orden y el total (suma del costo del servicio y del repuesto).
- **Cancelar Factura:**
  - Permite retirar la última factura (simulando el pago del servicio).

### 4.5. Bitácora
- **Descripción:** Registra la relación entre vehículos y repuestos utilizados en cada servicio mediante una matriz dispersa.
- **Uso:** Cada vez que se genere un servicio, la bitácora se actualiza para reflejar el detalle del servicio.

## 5. Navegación por la Interfaz

El sistema cuenta con varias ventanas, entre las que destacan:

- **LoginWindow:** Pantalla inicial para la autenticación.
- **MainWindow:** Menú principal con opciones para carga masiva, ingreso individual, gestión de usuarios, generación de servicios, cancelación de facturas y cierre de sesión.
- **Ventanas Específicas:**  
  - *CargaMasivaWindow:* Para la carga de datos en bloque.
  - *IngresoUsuarioWindow:* Para el ingreso individual de usuarios.
  - *EditarUsuarioWindow:* Para la edición y gestión de usuarios.
  - *CrearServicioWindow:* Para la generación de servicios.
  - *FacturacionWindow:* Para visualizar y cancelar facturas.

## 6. Recomendaciones de Uso

- **Verificar Datos:** Asegurarse de que los archivos JSON tengan la estructura correcta antes de realizar la carga masiva.
- **Manejo de Errores:** El sistema mostrará mensajes de error si se intenta registrar información incorrecta o inexistente.
- **Seguridad:** Utilizar siempre las credenciales asignadas y mantenerlas seguras.

---

¡Disfruta de la experiencia con AutoGest Pro!
