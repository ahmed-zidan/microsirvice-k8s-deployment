using System.Text;
using System.Text.Json;
using PlatformService.Api.Dtos;
using RabbitMQ.Client;

namespace PlatformService.Api.AsyncDataServices
{
    public class MessageBusClient : IMessageBusClient
    {
        private readonly IConfiguration _configuration;
        private IConnection? _connection;
        private IChannel? _channel;

        public MessageBusClient(IConfiguration configuration)
        {
            _configuration = configuration;

            InitializeRabbitMQ().GetAwaiter().GetResult();
        }

        private async Task InitializeRabbitMQ()
        {
            var factory = new ConnectionFactory()
            {
                HostName = _configuration["RabbitMQHost"],
                Port = int.Parse(_configuration["RabbitMQPort"])
            };

            try
            {
                _connection = await factory.CreateConnectionAsync();
                _channel = await _connection.CreateChannelAsync();

                await _channel.ExchangeDeclareAsync(
                    exchange: "trigger",
                    type: ExchangeType.Fanout
                );

                _connection.ConnectionShutdownAsync += (sender, args) =>
                {
                    Console.WriteLine("--> RabbitMQ connection shutdown");
                    return Task.CompletedTask;
                };

                Console.WriteLine("--> Connected to RabbitMQ");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Could not connect: {ex.Message}");
            }
        }

        public async Task PublishNewPlatform(PlatformPublishedDto dto)
        {
            if(_connection.IsOpen == true)
            {
                Console.WriteLine("--> RabbitMQ connection is open");
                var message = JsonSerializer.Serialize(dto);
                var body = Encoding.UTF8.GetBytes(message);

                await _channel.BasicPublishAsync(
                    exchange: "trigger",
                    routingKey: "",
                    body: body
                );

                Console.WriteLine($"--> Sent: {message}");

            }
            else
            {
                Console.WriteLine("--> RabbitMQ connection is closed");
            }
           
        }

        public void Dispose()
        {
            Console.WriteLine("MessageBus Disposed");
            if (_channel?.IsOpen == true)
            {
                _channel?.Dispose();

                _connection?.Dispose();
            }
        }
    }
}