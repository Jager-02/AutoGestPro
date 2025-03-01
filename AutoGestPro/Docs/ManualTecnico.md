# Manual Técnico - AutoGest Pro

## 1. Descripción General

AutoGest Pro es un sistema de gestión para talleres de reparación de vehículos. Está diseñado para simplificar el manejo de información relativa a usuarios, vehículos, repuestos, servicios, facturación y bitácora. El sistema se implementa en C# utilizando estructuras de datos personalizadas y una interfaz gráfica basada en GTK.

## 2. Arquitectura del Sistema

### 2.1. Modelo de Datos

Las principales entidades del sistema son:

- **Usuario:**  
  - Atributos: ID, Nombres, Apellidos, Correo, Contraseña.
- **Vehículo:**  
  - Atributos: ID, ID_Usuario, Marca, Modelo, Placa.
- **Repuesto:**  
  - Atributos: ID, Nombre_repuesto, Detalles, Costo.
- **Servicio:**  
  - Atributos: ID, Id_Repuesto, Id_Vehiculo, Detalles, Costo.
- **Factura:**  
  - Atributos: ID, ID_Orden, Total.
- **Bitácora (BitacoraEntry):**  
  - Relaciona vehículos y repuestos utilizados en un servicio.

### 2.2. Estructuras de Datos Utilizadas

El sistema implementa diversas estructuras de datos para la gestión interna:

- **Lista Simple:** Para almacenar usuarios.
- **Lista Doblemente Enlazada:** Para gestionar los vehículos.
- **Lista Circular:** Para administrar repuestos.
- **Cola:** Para gestionar el orden de atención de los servicios.
- **Pila:** Para almacenar y gestionar las facturas.
- **Matriz Dispersa:** Para la bitácora de servicios, registrando la relación entre vehículos y repuestos.

## 3. Módulos y Componentes

### 3.1. Módulos de Negocio

- **UserManager:**  
  Gestiona el registro, eliminación, visualización y carga de usuarios desde un archivo JSON.

- **VehicleManager:**  
  Permite la carga masiva, inserción, eliminación y visualización de vehículos mediante una lista doblemente enlazada.

- **RepuestoManager:**  
  Utiliza una lista circular para la administración de repuestos, permitiendo agregar, eliminar y cargar datos desde JSON.

- **ServicioManager:**  
  Administra la cola de servicios, permitiendo encolar, atender y mostrar servicios pendientes.

- **FacturaManager:**  
  Gestiona las facturas utilizando una pila, permitiendo agregar nuevas facturas y cancelar la última registrada.

- **BitacoraManager:**  
  Se encarga de la actualización y visualización de la bitácora, implementada mediante una matriz dispersa.

### 3.2. Interfaces Gráficas

El sistema utiliza la biblioteca GTK para la creación de interfaces gráficas. Las ventanas principales son:

- **LoginWindow:** Para la autenticación de usuarios.
- **MainWindow:** Menú principal para acceso a las funcionalidades (cargas masivas, ingreso individual, gestión de usuarios, generación de servicios y facturación).
- **Ventanas Específicas:**  
  - *CargaMasivaWindow*: Interfaz para realizar cargas masivas de datos.
  - *IngresoUsuarioWindow*: Para el registro manual de usuarios.
  - *EditarUsuarioWindow*: Para la edición de la información del usuario.
  - *CrearServicioWindow*: Para la generación de servicios de reparación.
  - *FacturacionWindow*: Para la visualización y cancelación de facturas.

## 4. Consideraciones de Desarrollo

- **Lenguaje y Herramientas:**  
  El proyecto está desarrollado en C# y utiliza el IDE de preferencia del desarrollador. Se utiliza código unsafe y punteros para algunas operaciones con listas, de acuerdo con los requisitos.

- **Carga Masiva y Validación:**  
  La carga masiva se realiza a través de archivos JSON. Cada entidad debe contar con la estructura definida en el formato JSON (ver [EDD]Proyecto1.pdf).

- **Reportes Visuales:**  
  Se utiliza Graphviz para la generación de reportes gráficos de las estructuras de datos (listas, pila, cola y matriz dispersa).

- **Integración y Repositorio:**  
  Cada fase del proyecto debe ser agrupada en un repositorio de GitHub con el nombre `[EDD]1S2025_carnet`, con las fases identificadas adecuadamente.

## 5. Compilación y Ejecución

1. **Compilación:**
   - Utilizar el compilador de C# (por ejemplo, el comando `dotnet build`) para compilar el proyecto.
   - Asegurarse de tener instaladas las dependencias necesarias (GTK, librerías de JSON, etc.).

2. **Ejecución:**
   - Ejecutar el proyecto desde la terminal o el IDE configurado.
   - La aplicación iniciará mostrando la ventana de Login.

## 6. Notas Finales

- **Errores y Excepciones:**  
  Cada módulo cuenta con manejo básico de excepciones para la carga y procesamiento de datos. Se recomienda revisar los mensajes en consola para identificar problemas durante la ejecución.

- **Actualizaciones:**  
  Se debe mantener la documentación actualizada conforme se realicen cambios en la lógica de negocio o en la interfaz gráfica.

---

Esta documentación técnica está orientada a desarrolladores y personal de soporte para el correcto mantenimiento y extensión del sistema.
