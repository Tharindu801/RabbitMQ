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
    // IRequestHandler -> mediator 
    public class TransferCommandHandler : IRequestHandler<CreateTransferCommand, bool>
    {
        private readonly IEventBus _bus;
        public TransferCommandHandler(IEventBus bus)
        {
            _bus = bus;
        }

        // only register one handler per command
        //The command lifecycle finishes at this point.
        public Task<bool> Handle(CreateTransferCommand request, CancellationToken cancellationToken)
        {
            // handler can do multiple things
            // 1. Create transfer in DB
            // 2. Notify other systems -> Publish event to RabbitMQ
            // 3. Validation, logging, logics, etc....

            //Publish event to RabbitMQ

            _bus.publish(new TransferCreatedEvent(request.Name,request.Age,request.Address,request.MobileNumber));

            return Task.FromResult(true);
        }
    }
}
