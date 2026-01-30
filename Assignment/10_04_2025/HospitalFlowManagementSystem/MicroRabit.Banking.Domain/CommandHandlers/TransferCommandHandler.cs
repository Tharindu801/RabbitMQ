using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using HospitalFlowManagementSystem.ReceptionService.Domain.Commands;
using HospitalFlowManagementSystem.ReceptionService.Domain.Events;
using HospitalFlowManagementSystem.Domain.Core.Bus;

namespace HospitalFlowManagementSystem.ReceptionService.Domain.CommandHandlers
{
    public class TransferCommandHandler : IRequestHandler<CreateTransferCommand, bool>
    {
        private readonly IEventBus _bus;
        public TransferCommandHandler(IEventBus bus)
        {
            _bus = bus;
        }
        public Task<bool> Handle(CreateTransferCommand request, CancellationToken cancellationToken)
        {
            //Publish event to RabbitMQ

            _bus.publish(new TransferCreatedEvent(request.Name,request.Age,request.Address,request.MobileNumber));

            return Task.FromResult(true);
        }
    }
}
