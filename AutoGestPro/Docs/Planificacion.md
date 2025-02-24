# Planificación del Proyecto: AutoGest Pro Fase 1

Este documento describe la planificación del proyecto en 4 días, basado en el enunciado recibido. Se abordan desde la fase de análisis y diseño, hasta la implementación y documentación final.

---

## Día 1: Análisis, Diseño y Configuración del Entorno

1. **Revisión del Enunciado y Requerimientos**
   - Leer y analizar el documento del proyecto para comprender todos los requerimientos funcionales y no funcionales.
   - Identificar las entidades principales: Usuarios, Vehículos, Repuestos, Servicios, Facturas y Bitácora.
   - Determinar el uso de estructuras de datos específicas: listas, pilas, colas y matriz dispersa, además del uso de unsafe code en C#.

2. **Configuración del Entorno de Desarrollo**
   - **Instalación y Configuración del IDE:**  
     Elegir un IDE compatible con C# en Linux (por ejemplo, Visual Studio Code o MonoDevelop).
   - **Instalación de Dependencias:**  
     - Instalar .NET SDK.
     - Instalar y configurar GTK para la interfaz gráfica.
     - Instalar Graphviz para la generación de reportes visuales.
   - **Creación del Repositorio en GitHub:**  
     Crear un repositorio con el nombre **[EDD]1S2025_carnet** y organizar una carpeta para "Fase1".

3. **Diseño del Sistema y Arquitectura**
   - Definir la arquitectura general y los módulos principales del sistema.
   - Elaborar diagramas de clases y flujo que reflejen el uso de:
     - Lista simplemente enlazada para **Usuarios**.
     - Lista doblemente enlazada para **Vehículos** (usando unsafe code y punteros).
     - Lista circular para **Repuestos**.
     - Cola para **Servicios**.
     - Pila para **Facturas**.
     - Matriz dispersa para **Bitácora**.
   - Especificar la funcionalidad de carga masiva (lectura de JSON) y el ingreso manual.

4. **Planificación y Distribución de Tareas**
   - Elaborar un cronograma detallado con tiempos estimados para cada actividad.
   - Definir hitos importantes y realizar commits periódicos en el repositorio.

---

## Día 2: Implementación de Estructuras de Datos y Funcionalidades Básicas

1. **Programación de las Estructuras de Datos**
   - Implementar en C# las estructuras de datos: listas, pila, cola y matriz dispersa.
   - Desarrollar métodos CRUD para las siguientes entidades:
     - **Usuarios:** Crear, editar, ver y eliminar.
     - **Vehículos:** Implementar la lista doblemente enlazada utilizando unsafe code.
     - **Repuestos:** Uso de lista circular.

2. **Implementación de la Carga de Datos**
   - Programar la carga masiva de archivos JSON para **Usuarios**, **Vehículos** y **Repuestos**.
   - Desarrollar el ingreso manual de estas entidades.

3. **Sistema de Autenticación**
   - Desarrollar la pantalla de inicio de sesión, asegurando el acceso del usuario root (credenciales: *root@gmail.com* / *root123*).

4. **Pruebas Iniciales y Commit en GitHub**
   - Realizar pruebas unitarias básicas para cada módulo.
   - Registrar los avances en el repositorio.

---

## Día 3: Funcionalidades Avanzadas y Generación de Reportes

1. **Generación y Gestión de Servicios**
   - Programar la funcionalidad para generar un servicio, validando la existencia del vehículo y repuesto.
   - Integrar la generación automática de una factura en la pila, con:
     - ID
     - ID_Orden
     - Total (suma del costo del servicio y del repuesto)
   - Actualizar la matriz dispersa (bitácora) con el detalle de la orden.
   - Implementar la función de “Cancelar Factura” que retire el elemento de la pila y muestre sus datos.

2. **Generación de Reportes con Graphviz**
   - Configurar e integrar Graphviz para crear reportes visuales de:
     - Lista de vehículos.
     - Pila de facturas.
     - Cola de servicios.
     - Matriz dispersa de repuestos (bitácora).

3. **Pruebas de Integración**
   - Realizar pruebas integradas de las nuevas funcionalidades y corregir errores.

---

## Día 4: Desarrollo de la Interfaz Gráfica, Integración Final y Documentación

1. **Desarrollo de la Interfaz con GTK**
   - Diseñar y programar la interfaz gráfica:
     - Ventana de inicio de sesión.
     - Menú principal y formularios para cada funcionalidad (gestión de usuarios, carga masiva, ingreso manual, generación de servicio, cancelación de factura, reportes, etc.).

2. **Integración Completa**
   - Vincular la interfaz gráfica con el backend desarrollado.
   - Realizar pruebas end-to-end para asegurar la correcta interacción de todos los componentes.

3. **Documentación y Preparación Final**
   - Elaborar el **Manual de Usuario** y el **Manual Técnico** en formato Markdown.
   - Actualizar el repositorio de GitHub con el código fuente, documentación y estructura del proyecto.
   - Agregar a los auxiliares colaborativos en el repositorio según lo especificado.
   - Realizar pruebas finales y ajustes antes de la entrega (fecha límite: 28/02/2025 a las 23:59).

---

Esta planificación está diseñada para distribuir equitativamente las tareas del proyecto, asegurando que se aborden todas las funcionalidades críticas y que se integre de manera efectiva la generación de reportes y la documentación final.

