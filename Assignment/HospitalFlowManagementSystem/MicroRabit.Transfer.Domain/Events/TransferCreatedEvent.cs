using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.Domain.Core.Events;

namespace HospitalFlowManagementSystem.Transfer.Domain.Events
{
    // The producer and consumer must have the same name for the event (TransferCreatedEvent).
    public class TransferCreatedEvent : Event
	{
        public string Name { get; protected set; }
        public int Age { get; protected set; }
        public string Address { get; protected set; }
        public string MobileNumber { get; protected set; }

        public TransferCreatedEvent(string name, int age, string address, string mobileNumber) { 
            Name = name;
            Age = age;
            Address = address;
            MobileNumber = mobileNumber;
        }
	}
}
