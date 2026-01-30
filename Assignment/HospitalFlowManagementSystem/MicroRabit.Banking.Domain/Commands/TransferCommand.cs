using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.Domain.Core.Commands;

namespace HospitalFlowManagementSystem.ReceptionService.Domain.Commands
{
    public abstract class TransferCommand : Command
    {
        public string Name { get; protected set; }
        public int Age { get; protected set; }
        public string Address { get; protected set; }
        public string MobileNumber { get; protected set; }
    }
}
