using SmartToll;
using System;
using System.Collections.Generic;

namespace SmartToll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal tarifaBase = 1000m;

            List<Vehiculo> vehiculos = new List<Vehiculo>();

            vehiculos.Add(new Particular("AB123CD", 3000m));
            vehiculos.Add(new Particular("EF456GH", 500m));

            vehiculos.Add(new Camion("IJ789KL", 12000m, 5));
            vehiculos.Add(new Camion("MN012OP", 2500m, 3));

            Console.WriteLine("Sistema de Peaje SmartToll");
            Console.WriteLine("");

            foreach (Vehiculo vehiculo in vehiculos)
            {
                Console.WriteLine(vehiculo.PagarPeaje(tarifaBase));
            }
            Console.WriteLine("");
            Console.WriteLine("Fin del procesamiento");

            Console.ReadKey();
        }
    }
}