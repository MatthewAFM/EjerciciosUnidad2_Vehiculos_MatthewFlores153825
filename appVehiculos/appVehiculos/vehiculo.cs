using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appVehiculos
{
    public abstract class vehiculo
    {
        public string marca { get; set; }
        public string modelo { get; set; }
        public int anio { get; set; }

        public vehiculo(string marca, string modelo, int anio)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.anio = anio;
        }

        public abstract double calcularImpuesto(); //Método abstracto para calcular el impuesto
    }
}
