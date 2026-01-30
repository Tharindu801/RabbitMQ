using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.Transfer.Domain.Models;

using MicroRabbit.MVC.Models.DTO;


namespace HospitalFlowManagementSystem.Transfer.Domain.Interfaces
{
	public interface ITransferRepository
	{
		IEnumerable<TransferDto> GetPatientLogs();
		void Add(TransferDto patientLog);
	}
}
