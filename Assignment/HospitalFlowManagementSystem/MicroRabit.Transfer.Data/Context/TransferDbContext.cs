using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HospitalFlowManagementSystem.Transfer.Domain.Models;

using Microsoft.EntityFrameworkCore;

namespace HospitalFlowManagementSystem.Transfer.Data.Context
{
	public class TransferDbContext : DbContext
	{
		public TransferDbContext(DbContextOptions options): base(options) { 
		}

		public DbSet<PatientLog> PatientLogs { get; set; }
	}

}
