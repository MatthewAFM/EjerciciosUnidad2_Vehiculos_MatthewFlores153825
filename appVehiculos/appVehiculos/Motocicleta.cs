using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appVehiculos
{
    public class Motocicleta : vehiculo
    {
        public int Cilindraje { get; set; }

        public Motocicleta(string marca, string modelo, int anio, int cilindraje)
            : base(marca, modelo, anio)
        {
            Cilindraje = cilindraje;
        }

        public override double calcularImpuesto()
        {
            return 0.03 * Cilindraje;
        }
    }
}
