using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DIA_01_06.Models
{
     public class SensorTemperatura : Sensor
    {
        private readonly Random _random = new();

        public SensorTemperatura()
            : base("Temperatura", "°C")
        {
        }

        public override double GerarLeitura()
        {
            return Math.Round(_random.NextDouble() * 15 + 20, 1);
        }
    }
}