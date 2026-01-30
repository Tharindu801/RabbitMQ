using HospitalFlowManagementSystem.Transfer.Application.Interfaces;
using HospitalFlowManagementSystem.Transfer.Domain.Models;

using MicroRabbit.MVC.Models.DTO;

using Microsoft.AspNetCore.Mvc;

namespace HospitalFlowManagementSystem.Transfer.Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class TransferController : ControllerBase
	{
        private readonly ITransferService _trasferService;
		public TransferController(ITransferService transferService) { 
			_trasferService = transferService;
		}

        [HttpGet]
        public ActionResult<IEnumerable<TransferDto>> Get()
        {
            return Ok(_trasferService.GetPatientLogs());
        }


    }
}
