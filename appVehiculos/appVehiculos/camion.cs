using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appVehiculos
{
    public class Camion : vehiculo
    {
        public int CapacidadToneladas { get; set; }

        public Camion(string marca, string modelo, int anio, int capacidadToneladas)
            : base(marca, modelo, anio)
        {
            CapacidadToneladas = capacidadToneladas;
        }

        public override double calcularImpuesto()
        {
            int antiguedad = DateTime.Now.Year - anio;
            return (100 * CapacidadToneladas) + (50 * antiguedad);
        }
    }
}
