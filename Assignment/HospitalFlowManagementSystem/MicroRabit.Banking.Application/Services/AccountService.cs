using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.ReceptionService.Application.Interfaces;
using HospitalFlowManagementSystem.ReceptionService.Application.Models;
using HospitalFlowManagementSystem.ReceptionService.Domain.Commands;
using HospitalFlowManagementSystem.ReceptionService.Domain.Interfaces;
using HospitalFlowManagementSystem.ReceptionService.Domain.Models;
using HospitalFlowManagementSystem.Domain.Core.Bus;

namespace HospitalFlowManagementSystem.ReceptionService.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IEventBus _bus;
        public AccountService( IEventBus bus)
        {
            _bus = bus;
        }

        public void Transfer(AccountTransfer accountTransfer)
        {
            // Start to make use of event bus to use mediator to send the command over
            // and then that will trigger in handler the publish event to the rabbitMQ
            var createTransferCommand = new CreateTransferCommand(
                    accountTransfer.Name,
                    accountTransfer.Age,
                accountTransfer.Address,
                accountTransfer.MobileNumber
                );

            // but to trigger the handler, must explicitly send the command using mediatoR(IMediator)
            _bus.SendCommand(createTransferCommand);
        }
    }
}