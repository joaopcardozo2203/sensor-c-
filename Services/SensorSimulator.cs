using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;
using DIA_01_06.Models;

namespace DIA_01_06.Services
{
    public class SensorSimulator
    {
        private readonly MqttService _mqtt;

        public SensorSimulator(MqttService mqtt)
        {
            _mqtt = mqtt;
        }

        public async Task ExecutarAsync()
        {
            List<Sensor> sensores = new List<Sensor>()
            {
                new SensorTemperatura(),
                new SensorProximidade(),
                new SensorSonoridade()
            };

            while (true)
            {
                foreach (var sensor in sensores)
                {
                    double valor = sensor.GerarLeitura();

                    var dados = new
                    {
                        sensor = sensor.Nome,
                        valor = valor,
                        unidade = sensor.UnidadeMedida,
                        data = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    };

                    string json = JsonSerializer.Serialize(dados);

                    await _mqtt.PublicarAsync(
                        $"escola/sensores/{sensor.Nome.ToLower()}",
                        json
                    );

                    Console.WriteLine(json);
                }

                await Task.Delay(3000);
            }
        }
    }
}