using System.Text;

using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var factory = new ConnectionFactory() { HostName = "localhost"};

using (var connection = factory.CreateConnection())
using (var channel = connection.CreateModel())
{
    channel.QueueDeclare("BasicTest",false,false,false,null);
    var consumer = new EventingBasicConsumer(channel);
    consumer.Received += (model, ae) =>
    {
        var body = ae.Body;
        var message = Encoding.UTF8.GetString(body);
        Console.WriteLine(message);
    };

    channel.BasicConsume("BasicTest", true, consumer);

    Console.WriteLine("Press [Enter] to exit the Consumer");
    Console.ReadLine();

}
