using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DIA_01_06.Models
{
      public class SensorSonoridade : Sensor
    {
        private readonly Random _random = new();

        public SensorSonoridade()
            : base("Sonoridade", "dB")
        {
        }

        public override double GerarLeitura()
        {
            return Math.Round(_random.NextDouble() * 80 + 20, 0);
        }
    }
}