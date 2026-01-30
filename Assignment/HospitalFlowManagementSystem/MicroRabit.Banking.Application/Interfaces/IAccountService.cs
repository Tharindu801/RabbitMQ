using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.ReceptionService.Application.Models;
using HospitalFlowManagementSystem.ReceptionService.Domain.Models;

namespace HospitalFlowManagementSystem.ReceptionService.Application.Interfaces
{
    public interface IAccountService
    {
        void Transfer(AccountTransfer accountTransfer);
    }
}
