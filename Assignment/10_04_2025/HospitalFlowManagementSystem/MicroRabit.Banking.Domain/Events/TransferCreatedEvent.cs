using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.Domain.Core.Events;

namespace HospitalFlowManagementSystem.ReceptionService.Domain.Events
{
	public class TransferCreatedEvent : Event
	{
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string MobileNumber { get; set; }

        public TransferCreatedEvent(string name, int age, string address, string mobileNumber) {

            Name = name;
            Age = age;
            Address = address;
            MobileNumber = mobileNumber;
		}
	}
}
