using appVehiculos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Auto : vehiculo
{
    public int Cilindraje { get; set; }

    public Auto(string marca, string modelo, int anio, int cilindraje)
        : base(marca, modelo, anio)
    {
        Cilindraje = cilindraje;
    }

    public override double calcularImpuesto()
    {
        return 0.05 * Cilindraje * anio;
    }
}
