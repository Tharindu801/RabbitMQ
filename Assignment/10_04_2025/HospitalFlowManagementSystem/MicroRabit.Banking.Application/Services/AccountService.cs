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
        private readonly IAccountRepository _accountRepository;
        private readonly IEventBus _bus;
        public AccountService(IAccountRepository accountRepository, IEventBus bus)
        {
            _accountRepository = accountRepository;
            _bus = bus;
        }
        public IEnumerable<Patient> GetAccounts()
        {
            return _accountRepository.GetAccounts();
        }

        public void Transfer(AccountTransfer accountTransfer)
        {
            var createTransferCommand = new CreateTransferCommand(
                    accountTransfer.Name,
                    accountTransfer.Age,
                accountTransfer.Address,
                accountTransfer.MobileNumber
                );

            _bus.SendCommand(createTransferCommand);
        }
    }
}