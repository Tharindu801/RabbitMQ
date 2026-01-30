using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

using MediatR;

using HospitalFlowManagementSystem.Domain.Core.Bus;
using HospitalFlowManagementSystem.Domain.Core.Commands;
using HospitalFlowManagementSystem.Domain.Core.Events;

using Microsoft.Extensions.DependencyInjection;

using Newtonsoft.Json;

using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace HospitalFlowManagementSystem.Infra.Bus
{
	public sealed class RabbitMQBus : IEventBus
	{
		private readonly IMediator _mediator;
		// knows about which subscriptions are tied to which handlers and events
		private readonly Dictionary<string, List<Type>> _handlers;
		private readonly List<Type> _eventTypes;
		private readonly IServiceScopeFactory _serviceScopeFactory;
		public RabbitMQBus(IMediator mediator, IServiceScopeFactory serviceScopeFactory)
		{
			_mediator = mediator;
			_serviceScopeFactory = serviceScopeFactory;
			_handlers = new Dictionary<string, List<Type>>();
			_eventTypes = new List<Type>();
		}
		public Task SendCommand<T>(T command) where T : Command
		{
			return _mediator.Send(command);
		}

		// This used for different microservices to publish events.
		public void publish<T>(T @event) where T : Event
		{
			var factory = new ConnectionFactory() { HostName = "localhost" };
			using (var connection = factory.CreateConnection())
			using (var channel = connection.CreateModel())
			{
				var eventName = @event.GetType().Name;
				channel.QueueDeclare(eventName, false, false, false, null);
				var message = JsonConvert.SerializeObject(@event);
				var body = Encoding.UTF8.GetBytes(message);

				channel.BasicPublish("", eventName, null, body);
			}

		}

		public void Subscribe<T, TH>()
			where T : Event
			where TH : IEventHandler<T>
		{
			var eventName = typeof(T).Name;
			var handlerType = typeof(TH);

			if (!_eventTypes.Contains(typeof(T)))
			{
				_eventTypes.Add(typeof(T));
			}

			if (!_handlers.ContainsKey(eventName))
			{
				_handlers.Add(eventName, new List<Type>());
			}

			if (_handlers[eventName].Any(s => s.GetType() == handlerType))
			{
				throw new ArgumentException($"Handler Type {handlerType.Name} already is registered for '{eventName}'", nameof(handlerType));
			}

			_handlers[eventName].Add(handlerType);

			StartBasicConsume<T>();
		}

		private void StartBasicConsume<T>() where T : Event
		{
			var factory = new ConnectionFactory()
			{
				HostName = "localhost",
				DispatchConsumersAsync = true, // asynchronous consumer
			};

			var connection = factory.CreateConnection();
			var channel = connection.CreateModel();

			var eventName = typeof(T).Name;

			channel.QueueDeclare(eventName, false, false, false, null);

			var consumer = new AsyncEventingBasicConsumer(channel);

            // listening for any messages in our queue. then it pick up that message 
            // and convert it to an actual object and then send it through bus to whoever's handling that type of event.
            consumer.Received += Consumer_Received; 

			channel.BasicConsume(eventName, true, consumer);
		}

		private async Task Consumer_Received(object sender, BasicDeliverEventArgs @event)
		{
			var eventName = @event.RoutingKey;
			var message = Encoding.UTF8.GetString(@event.Body);

			try
			{
				// kick off event handler
				await ProcessEvent(eventName, message).ConfigureAwait(false);
			}
			catch (Exception ex)
			{
			}
		}

		private async Task ProcessEvent(string eventName, string message)
		{
			if (!_handlers.ContainsKey(eventName) || _handlers[eventName] == null)
			{
				throw new Exception($"No handler found for event: {eventName}");
			}

			if (_handlers.ContainsKey(eventName))
			{
				using (var scope = _serviceScopeFactory.CreateScope())
				{
					var subscriptions = _handlers[eventName];

					foreach (var subscription in subscriptions)
					{
						var handler = scope.ServiceProvider.GetService(subscription);
						if (handler == null) continue;
						var eventType = _eventTypes.SingleOrDefault(t => t.Name == eventName);
						//deserialize object to event
						var @event = JsonConvert.DeserializeObject(message, eventType);
						var conreteType = typeof(IEventHandler<>).MakeGenericType(eventType);
						// invoke main method our handler to do the work on any type of event
						//kick off the handle method inside of our handler and passing it this event
						// this does as main work of routing to the right handler in our microservices
						await (Task)conreteType.GetMethod("Handle").Invoke(handler, new object[] { @event });
					}
				}
				
			}
		}
	}
}
