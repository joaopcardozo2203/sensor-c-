using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DIA_01_06.Models
{
    public abstract class Sensor
    {
         public string Nome { get; set; }
        public string UnidadeMedida { get; set; }

        protected Sensor(string nome, string unidadeMedida)
        {
            Nome = nome;
            UnidadeMedida = unidadeMedida;
        }

        public abstract double GerarLeitura();
    }
}