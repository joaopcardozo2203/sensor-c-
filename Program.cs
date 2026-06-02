using DIA_01_06.Services;

var mqtt = new MqttService();

await mqtt.ConectarAsync();

var simulador = new SensorSimulator(mqtt);

await simulador.ExecutarAsync();