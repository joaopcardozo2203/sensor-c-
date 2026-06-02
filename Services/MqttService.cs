using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MQTTnet;

namespace DIA_01_06.Services
{
    public class MqttService
    {
        private readonly IMqttClient _client;

        public MqttService()
        {
            var factory = new MqttClientFactory();
            _client = factory.CreateMqttClient();
        }

        public async Task ConectarAsync()
        {
            var options = new MqttClientOptionsBuilder()
                .WithTcpServer("broker.hivemq.com", 1883)
                .Build();

            await _client.ConnectAsync(options);

            Console.WriteLine("Conectado ao HiveMQ");
        }

        public async Task PublicarAsync(string topico, string mensagem)
        {
            var mqttMessage = new MqttApplicationMessageBuilder()
                .WithTopic(topico)
                .WithPayload(Encoding.UTF8.GetBytes(mensagem))
                .Build();

            await _client.PublishAsync(mqttMessage);
        }
    }
}