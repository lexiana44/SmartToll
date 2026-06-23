using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartToll
{
    public class Camion : Vehiculo
    {
        public int Ejes { get; set; }

        public Camion(string patente, decimal saldo, int ejes)
            : base(patente, saldo)
        {
            Ejes = ejes;
        }

        public override string PagarPeaje(decimal tarifa)
        {
            decimal tarifaFinal = tarifa * Ejes;

            bool descuentoAplicado = false;

            if (Ejes > 4)
            {
                tarifaFinal *= 0.90m;
                descuentoAplicado = true;
            }

            if (Saldo >= tarifaFinal)
            {
                Saldo -= tarifaFinal;

                string mensaje = $"Camión {Patente}: peaje abonado por ${tarifaFinal}. Saldo restante: ${Saldo}.";

                if (descuentoAplicado)
                {
                    mensaje += " Se aplicó un descuento del 10% por cantidad de ejes.";
                }

                return mensaje;
            }

            return $"Camión {Patente}: paso denegado. Saldo insuficiente.";
        }
    }
}