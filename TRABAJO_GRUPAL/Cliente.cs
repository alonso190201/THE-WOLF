using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRABAJO_GRUPAL
{
    class Cliente
    {
        public string Nombre { get; set; }
        public double Saldo { get; private set; }

        public Cliente(string nombre)
        {
            Nombre = nombre;
            Saldo = 3500; // saldo inicial
        }

        public void Depositar(double monto)
        {
            Saldo += monto;
        }

        public bool Retirar(double monto)
        {
            if (monto <= Saldo)
            {
                Saldo -= monto;
                return true;
            }
            return false;
        }

    }
}
