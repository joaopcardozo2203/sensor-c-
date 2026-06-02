using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DIA_01_06.Models
{
    public class SensorProximidade : Sensor
    {
        private readonly Random _random = new();

        public SensorProximidade()
            : base("Proximidade", "cm")
        {
        }

        public override double GerarLeitura()
        {
            return Math.Round(_random.NextDouble() * 200, 0);
        }
    }
}