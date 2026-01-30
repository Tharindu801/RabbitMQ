using HospitalFlowManagementSystem.ReceptionService.Application.Interfaces;
using HospitalFlowManagementSystem.ReceptionService.Application.Models;
using HospitalFlowManagementSystem.ReceptionService.Domain.Models;

using Microsoft.AspNetCore.Mvc;

namespace HospitalFlowManagementSystem.ReceptionService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceptionServiceController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public ReceptionServiceController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost]
        public IActionResult Post([FromBody] AccountTransfer accountTransfer) { 
            _accountService.Transfer(accountTransfer);
            return Ok(accountTransfer);
        }
    }
}
