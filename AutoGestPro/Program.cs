using System;
using AutoGestPro.Business;
using AutoGestPro.Models;

namespace AutoGestPro
{
    class Program
    {
        static void Main(string[] args)
        {
            // Instanciar managers
            UserManager userManager = new UserManager();
            VehicleManager vehicleManager = new VehicleManager();
            RepuestoManager repuestoManager = new RepuestoManager();
            ServicioManager servicioManager = new ServicioManager();
            FacturaManager facturaManager = new FacturaManager();

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n===== Menú Principal =====");
                Console.WriteLine("1. Gestión de Usuarios");
                Console.WriteLine("2. Gestión de Vehículos");
                Console.WriteLine("3. Gestión de Repuestos");
                Console.WriteLine("4. Gestión de Servicios");
                Console.WriteLine("5. Gestión de Facturas");
                Console.WriteLine("6. Salir");
                Console.Write("Selecciona una opción: ");
                string opcion = Console.ReadLine() ?? "6";

                switch (opcion)
                {
                    case "1":
                        // Llamada a función de gestión de usuarios (implementada previamente)
                        GestionUsuarios(userManager);
                        break;
                    case "2":
                        GestionVehiculos(vehicleManager);
                        break;
                    case "3":
                        GestionRepuestos(repuestoManager);
                        break;
                    case "4":
                        GestionServicios(servicioManager, facturaManager);
                        break;
                    case "5":
                        GestionFacturas(facturaManager);
                        break;
                    case "6":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
            Console.WriteLine("Saliendo del programa. Presiona cualquier tecla para cerrar...");
            Console.ReadKey();
        }

        // Ejemplo de submenú para servicios
        static void GestionServicios(ServicioManager servicioManager, FacturaManager facturaManager)
        {
            Console.Write("Ingresa el ID del servicio: ");
            int idServicio = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingresa el ID del vehículo: ");
            int idVehiculo = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingresa el ID del repuesto: ");
            int idRepuesto = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingresa detalles del servicio: ");
            string detalles = Console.ReadLine() ?? "";
            Console.Write("Ingresa el costo del servicio: ");
            double costoServicio = double.Parse(Console.ReadLine() ?? "0");

            // Crear servicio y agregarlo a la cola
            Servicio servicio = new Servicio(idServicio, idRepuesto, idVehiculo, detalles, costoServicio);
            servicioManager.AgregarServicio(servicio);

            // En este ejemplo, se genera la factura inmediatamente;
            // suponemos que el costo del repuesto se conoce (puede obtenerse desde RepuestoManager)
            Console.Write("Ingresa el costo del repuesto: ");
            double costoRepuesto = double.Parse(Console.ReadLine() ?? "0");
            double total = costoServicio + costoRepuesto;
            Factura factura = new Factura(idServicio, idServicio, total);
            facturaManager.AgregarFactura(factura);
        }

        // Ejemplo de submenú para facturas
        static void GestionFacturas(FacturaManager facturaManager)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- Gestión de Facturas ---");
                Console.WriteLine("1. Cancelar factura (pop)");
                Console.WriteLine("2. Mostrar facturas");
                Console.WriteLine("3. Regresar al menú principal");
                Console.Write("Opción: ");
                string op = Console.ReadLine() ?? "3";
                switch (op)
                {
                    case "1":
                        facturaManager.CancelarFactura();
                        break;
                    case "2":
                        facturaManager.MostrarFacturas();
                        break;
                    case "3":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        static void GestionUsuarios(UserManager userManager)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- Gestión de Usuarios ---");
                Console.WriteLine("1. Carga masiva de usuarios (JSON)");
                Console.WriteLine("2. Agregar usuario manualmente");
                Console.WriteLine("3. Eliminar usuario por ID");
                Console.WriteLine("4. Mostrar usuarios");
                Console.WriteLine("5. Regresar al menú principal");
                Console.Write("Opción: ");
                string op = Console.ReadLine() ?? "5";
                switch (op)
                {
                    case "1":
                        Console.Write("Ingresa la ruta del archivo JSON de usuarios: ");
                        string ruta = Console.ReadLine() ?? "";
                        userManager.LoadUsersFromJSON(ruta);
                        break;
                    case "2":
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Nombres: ");
                        string nombres = Console.ReadLine() ?? "";
                        Console.Write("Apellidos: ");
                        string apellidos = Console.ReadLine() ?? "";
                        Console.Write("Correo: ");
                        string correo = Console.ReadLine() ?? "";
                        Console.Write("Contraseña: ");
                        string contrasenia = Console.ReadLine() ?? "";
                        userManager.AddUser(new Usuario(id, nombres, apellidos, correo, contrasenia));
                        Console.WriteLine("Usuario agregado.");
                        break;
                    case "3":
                        Console.Write("Ingresa el ID del usuario a eliminar: ");
                        int idEliminar = int.Parse(Console.ReadLine() ?? "0");
                        // Se crea un objeto Usuario con solo el ID para que el método de eliminación lo encuentre
                        userManager.RemoveUser(new Usuario(idEliminar, "", "", "", ""));
                        Console.WriteLine("Usuario eliminado (si existía).");
                        break;
                    case "4":
                        userManager.ShowUsers();
                        break;
                    case "5":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        static void GestionVehiculos(VehicleManager vehicleManager)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- Gestión de Vehículos ---");
                Console.WriteLine("1. Carga masiva de vehículos (JSON)");
                Console.WriteLine("2. Agregar vehículo manualmente");
                Console.WriteLine("3. Eliminar vehículo por ID");
                Console.WriteLine("4. Mostrar vehículos");
                Console.WriteLine("5. Regresar al menú principal");
                Console.Write("Opción: ");
                string op = Console.ReadLine() ?? "5";
                switch (op)
                {
                    case "1":
                        Console.Write("Ingresa la ruta del archivo JSON de vehículos: ");
                        string ruta = Console.ReadLine() ?? "";
                        vehicleManager.LoadVehiclesFromJSON(ruta);
                        break;
                    case "2":
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("ID_Usuario: ");
                        int idUsuario = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Marca: ");
                        string marca = Console.ReadLine() ?? "";
                        Console.Write("Modelo (año): ");
                        int modelo = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Placa: ");
                        string placa = Console.ReadLine() ?? "";
                        vehicleManager.InsertVehicle(new Vehiculo(id, idUsuario, marca, modelo, placa));
                        Console.WriteLine("Vehículo agregado.");
                        break;
                    case "3":
                        Console.Write("Ingresa el ID del vehículo a eliminar: ");
                        int idEliminar = int.Parse(Console.ReadLine() ?? "0");
                        vehicleManager.RemoveVehicle(idEliminar);
                        Console.WriteLine("Vehículo eliminado (si existía).");
                        break;
                    case "4":
                        vehicleManager.ShowVehicles();
                        break;
                    case "5":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        static void GestionRepuestos(RepuestoManager repuestoManager)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- Gestión de Repuestos ---");
                Console.WriteLine("1. Carga masiva de repuestos (JSON)");
                Console.WriteLine("2. Agregar repuesto manualmente");
                Console.WriteLine("3. Eliminar repuesto por ID");
                Console.WriteLine("4. Mostrar repuestos");
                Console.WriteLine("5. Regresar al menú principal");
                Console.Write("Opción: ");
                string op = Console.ReadLine() ?? "5";
                switch (op)
                {
                    case "1":
                        Console.Write("Ingresa la ruta del archivo JSON de repuestos: ");
                        string ruta = Console.ReadLine() ?? "";
                        repuestoManager.LoadRepuestosFromJSON(ruta);
                        break;
                    case "2":
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Repuesto (Nombre): ");
                        string nombre = Console.ReadLine() ?? "";
                        Console.Write("Detalles: ");
                        string detalles = Console.ReadLine() ?? "";
                        Console.Write("Costo: ");
                        double costo = double.Parse(Console.ReadLine() ?? "0");
                        repuestoManager.AddRepuesto(new Repuesto(id, nombre, detalles, costo));
                        Console.WriteLine("Repuesto agregado.");
                        break;
                    case "3":
                        Console.Write("Ingresa el ID del repuesto a eliminar: ");
                        int idEliminar = int.Parse(Console.ReadLine() ?? "0");
                        repuestoManager.RemoveRepuesto(idEliminar);
                        Console.WriteLine("Repuesto eliminado (si existía).");
                        break;
                    case "4":
                        repuestoManager.ShowRepuestos();
                        break;
                    case "5":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }
    }
}
