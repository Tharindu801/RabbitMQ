using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.ReceptionService.Domain.Models;

namespace HospitalFlowManagementSystem.ReceptionService.Domain.Interfaces
{
	public interface IAccountRepository
	{
		IEnumerable<Patient> GetAccounts();
	}
}
