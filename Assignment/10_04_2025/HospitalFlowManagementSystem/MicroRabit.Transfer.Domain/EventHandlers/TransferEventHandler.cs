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
	public class TransferEventHandler : IEventHandler<TransferCreatedEvent>
	{
		private readonly ITransferRepository _trasnferRepository;
        private readonly HttpClient _apiClient;
        public TransferEventHandler(ITransferRepository transferRepository, HttpClient httpClient)
        {
			_trasnferRepository = transferRepository;
            _apiClient = httpClient;

        }
		public Task Handle(TransferCreatedEvent @event)
		{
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
