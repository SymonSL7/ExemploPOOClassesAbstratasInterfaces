using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExemploPOOClassesAbstratasInterfaces.Models
{
    
    public sealed class Corrente : Conta
    {

        public int Tarifa { get; set; }

        public override void Creditar(decimal valor)
        {

            saldo += valor;

        }

    }
}