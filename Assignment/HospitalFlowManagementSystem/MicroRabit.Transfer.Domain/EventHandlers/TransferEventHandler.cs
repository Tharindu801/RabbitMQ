using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.Domain.Core.Bus;
using HospitalFlowManagementSystem.Transfer.Domain.Events;
using HospitalFlowManagementSystem.Transfer.Domain.Interfaces;
using HospitalFlowManagementSystem.Transfer.Domain.Models;

using MicroRabbit.MVC.Models.DTO;

using Newtonsoft.Json;

namespace HospitalFlowManagementSystem.Transfer.Domain.EventHandlers
{
    // TransferCreatedEvent this type of event handle in here
    public class TransferEventHandler : IEventHandler<TransferCreatedEvent>
	{
		private readonly ITransferRepository _trasnferRepository;
        public TransferEventHandler(ITransferRepository transferRepository)
        {
			_trasnferRepository = transferRepository;

        }
		public Task Handle(TransferCreatedEvent @event)
		{
            //sending a notification, updating a read model, logging etc, when the event is published.
            _trasnferRepository.Add(new TransferDto()
            {
                Name = @event.Name,
                Age = @event.Age,
                Address = @event.Address,
                MobileNumber = @event.MobileNumber
            });

            return Task.CompletedTask;
        }
	}
}
