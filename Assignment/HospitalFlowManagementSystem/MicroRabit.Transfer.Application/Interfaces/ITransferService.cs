using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.Transfer.Domain.Models;

using MicroRabbit.MVC.Models.DTO;

namespace HospitalFlowManagementSystem.Transfer.Application.Interfaces
{
    public interface ITransferService
    {
        IEnumerable<TransferDto> GetPatientLogs();
    }
}
