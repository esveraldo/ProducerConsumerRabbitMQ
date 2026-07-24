using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

public class Reciver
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

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            var body = eventArgs.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            Console.WriteLine($"Mensagem recebida: {message}");
            Console.WriteLine("Pressione qualquer tecla para sair...");

            Console.ReadKey();

            await channel.BasicAckAsync(
                deliveryTag: eventArgs.DeliveryTag,
                multiple: false);
        };

        await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer);

        Console.WriteLine($"Aguardando mensagens na fila '{queueName}'...");
        Console.WriteLine("Pressione qualquer tecla para sair...");

        Console.ReadKey();

        //await Task.Delay(Timeout.Infinite);
    }
}