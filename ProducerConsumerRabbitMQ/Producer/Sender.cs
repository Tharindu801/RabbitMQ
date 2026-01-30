
using System.Text;

using RabbitMQ.Client;

var factory = new ConnectionFactory() { HostName = "localhost"};

using(var connection = factory.CreateConnection())
using(var channel = connection.CreateModel()) {
    // channel use to create a queue and then publish a message
    channel.QueueDeclare("BasicTest", false, false, false, null);
    string message = "Getting started with .net core RabbitMQ";
    var body = Encoding.UTF8.GetBytes(message); 
    
    channel.BasicPublish("","BasicTest",null,body);
    Console.WriteLine("Sent message {0}..." , message);

}

Console.WriteLine("Press [Enter] key to exist the sender app.");
Console.ReadLine();