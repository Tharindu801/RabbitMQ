using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalFlowManagementSystem.ReceptionService.Domain.Commands
{
    public class CreateTransferCommand : TransferCommand
    {
        public CreateTransferCommand(string name, int age, string address, string mobileNumber) { 
            Name = name;
            Age = age;
            Address = address;
            MobileNumber = mobileNumber;
        }
    }
}
