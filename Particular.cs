using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartToll
{
    public class Particular : Vehiculo
    {
        public Particular(string patente, decimal saldo)
            : base(patente, saldo)
        {
        }

        public override string PagarPeaje(decimal tarifa)
        {
            if (Saldo >= tarifa)
            {
                Saldo -= tarifa;

                return $"Vehículo {Patente}: peaje abonado. Saldo restante: ${Saldo}.";
            }

            return $"Vehículo {Patente}: paso denegado. Saldo insuficiente.";
        }
    }
}