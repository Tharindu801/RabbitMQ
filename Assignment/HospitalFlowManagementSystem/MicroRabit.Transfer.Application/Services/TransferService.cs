using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.Domain.Core.Bus;
using HospitalFlowManagementSystem.Transfer.Application.Interfaces;
using HospitalFlowManagementSystem.Transfer.Domain.Interfaces;
using HospitalFlowManagementSystem.Transfer.Domain.Models;

using MicroRabbit.MVC.Models.DTO;



namespace HospitalFlowManagementSystem.Transfer.Application.Services
{
	public class TransferService : ITransferService
	{
		private readonly ITransferRepository _transferRepository;
		private readonly IEventBus _bus;
		public TransferService(ITransferRepository transferRepository, IEventBus bus)
		{
			_transferRepository = transferRepository;
			_bus = bus;
		}

		public IEnumerable<TransferDto> GetPatientLogs()
		{
			return _transferRepository.GetPatientLogs();
		}

	}
}
