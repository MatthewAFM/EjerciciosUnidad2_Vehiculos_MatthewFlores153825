using appVehiculos;

class Program
{
    static void Main(string[] args)
    {
        RegistroVehicular registro = new RegistroVehicular();
        int opcion;

        do
        {
            Console.WriteLine("\n--- Sistema de Gestión de Vehículos ---");
            Console.WriteLine("1. Agregar vehículo");
            Console.WriteLine("2. Mostrar impuestos de todos");
            Console.WriteLine("3. Mostrar impuesto total");
            Console.WriteLine("4. Mostrar vehículo con mayor impuesto");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    AgregarVehiculoMenu(registro);
                    break;
                case 2:
                    registro.MostrarImpuestos();
                    break;
                case 3:
                    Console.WriteLine($"Impuesto total: Q{registro.CalcularImpuestoTotal()}");
                    break;
                case 4:
                    registro.MostrarVehiculoMayorImpuesto();
                    break;
                case 5:
                    Console.WriteLine("Saliendo...");
                    break;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (opcion != 5);
    }

    // Método auxiliar para agregar vehículos
    static void AgregarVehiculoMenu(RegistroVehicular registro)
    {
        Console.WriteLine("Seleccione tipo de vehículo:");
        Console.WriteLine("1. Auto");
        Console.WriteLine("2. Motocicleta");
        Console.WriteLine("3. Camión");
        int tipo = int.Parse(Console.ReadLine());

        Console.Write("Marca: ");
        string marca = Console.ReadLine();
        Console.Write("Modelo: ");
        string modelo = Console.ReadLine();
        Console.Write("Año: ");
        int anio = int.Parse(Console.ReadLine());

        switch (tipo)
        {
            case 1:
                Console.Write("Cilindraje: ");
                int cilAuto = int.Parse(Console.ReadLine());
                registro.AgregarVehiculo(new Auto(marca, modelo, anio, cilAuto));
                break;
            case 2:
                Console.Write("Cilindraje: ");
                int cilMoto = int.Parse(Console.ReadLine());
                registro.AgregarVehiculo(new Motocicleta(marca, modelo, anio, cilMoto));
                break;
            case 3:
                Console.Write("Capacidad en toneladas: ");
                int toneladas = int.Parse(Console.ReadLine());
                registro.AgregarVehiculo(new Camion(marca, modelo, anio, toneladas));
                break;
        }

        Console.WriteLine("Vehículo agregado correctamente.");
    }
}