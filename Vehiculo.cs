using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartToll
{
    public class Vehiculo
    {
        private string _patente;

        public string Patente
        {
            get { return _patente; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _patente = "SIN-PATENTE";
                }
                else
                {
                    _patente = value;
                }
            }
        }

        public decimal Saldo { get; set; }

        public Vehiculo(string patente, decimal saldo)
        {
            Patente = patente;
            Saldo = saldo;
        }

        public virtual string PagarPeaje(decimal tarifa)
        {
            return $"El vehículo {Patente} intentó pagar el peaje.";
        }
    }
}
