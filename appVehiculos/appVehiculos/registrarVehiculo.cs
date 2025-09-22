using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appVehiculos
{
    public class RegistroVehicular
    {
        private List<vehiculo> vehiculos = new List<vehiculo>();

        public void AgregarVehiculo(vehiculo v)
        {
            vehiculos.Add(v);
        }

        public void MostrarImpuestos()
        {
            foreach (var v in vehiculos)
            {
                Console.WriteLine($"{v.marca} {v.modelo} ({v.anio}) - Impuesto: Q{v.calcularImpuesto()}");
            }
        }

        // Funcion extra 1: calcular el impuesto total de todos los vehículos
        public double CalcularImpuestoTotal()
        {
            double total = 0;
            foreach (var v in vehiculos)
            {
                total += v.calcularImpuesto();
            }
            return total;
        }

        // Funcion extra 2: mostrar el vehículo con mayor impuesto
        public void MostrarVehiculoMayorImpuesto()
        {
            if (vehiculos.Count == 0)
            {
                Console.WriteLine("No hay vehículos registrados.");
                return;
            }

            vehiculo mayor = vehiculos[0];
            foreach (var v in vehiculos)
            {
                if (v.calcularImpuesto() > mayor.calcularImpuesto())
                    mayor = v;
            }

            Console.WriteLine($"Vehículo con mayor impuesto: {mayor.marca} {mayor.modelo} ({mayor.anio}) - Q{mayor.calcularImpuesto()}");
        }
    }
}