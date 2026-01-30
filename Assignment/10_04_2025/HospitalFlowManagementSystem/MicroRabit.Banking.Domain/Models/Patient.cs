using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalFlowManagementSystem.ReceptionService.Domain.Models
{
	public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Age { get; set; }
        public string Address { get; set; }
        public string MobileNumber { get; set; }
    }
}
