using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.ReceptionService.Domain.Models;

using Microsoft.EntityFrameworkCore;

namespace HospitalFlowManagementSystem.ReceptionService.Data.Context
{
    public class ReceptionServiceDbContext : DbContext
    {
        public ReceptionServiceDbContext(DbContextOptions options): base(options) { 
        }
        
        public DbSet<Patient> Accounts { get; set; }
    }
}
