using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.ReceptionService.Data.Context;
using HospitalFlowManagementSystem.ReceptionService.Domain.Interfaces;
using HospitalFlowManagementSystem.ReceptionService.Domain.Models;

namespace HospitalFlowManagementSystem.ReceptionService.Data.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private ReceptionServiceDbContext _ctx;
        public AccountRepository(ReceptionServiceDbContext ctx) {
            _ctx = ctx;
        }

        public IEnumerable<Patient> GetAccounts()
        {
            return _ctx.Accounts;
        }
    }
}
