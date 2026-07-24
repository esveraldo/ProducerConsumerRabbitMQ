using System.Text;
using RabbitMQ.Client;

public class Sender
{
    public static async Task Main(string[] args)
    {
        const string queueName = "BasicTest";

        var factory = new ConnectionFactory
        {
            HostName = "rabbitmq",
            Port = 5672,
            UserName = "admin",
            Password = "admin123"
        };

        await using var connection =
            await factory.CreateConnectionAsync();

        await using var channel =
            await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        Console.Write("Digite a mensagem: ");

        var message = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine("Mensagem vazia. Nada foi enviado.");
            return;
        }

        var body = Encoding.UTF8.GetBytes(message);

        var properties = new BasicProperties
        {
            Persistent = true
        };

        await channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: queueName,
            mandatory: true,
            basicProperties: properties,
            body: body);

        Console.WriteLine($"Mensagem enviada: {message}");
    }
}