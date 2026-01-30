using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.Transfer.Data.Context;
using HospitalFlowManagementSystem.Transfer.Domain.Interfaces;
using HospitalFlowManagementSystem.Transfer.Domain.Models;

using MicroRabbit.MVC.Models.DTO;



namespace HospitalFlowManagementSystem.Transfer.Data.Repository
{
    public class TransferRepository : ITransferRepository
    {
        private static readonly List<TransferDto> _patientLogs = new List<TransferDto>();

		public IEnumerable<TransferDto> GetPatientLogs()
		{
            return _patientLogs.ToList();

        }

		public void Add(TransferDto patientLog)
		{
            _patientLogs.Add(patientLog);

        }
	}
}
