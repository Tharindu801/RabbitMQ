using MicroRabbit.MVC.Controllers;
using MicroRabbit.MVC.Models;
using MicroRabbit.MVC.Models.DTO;
using MicroRabbit.MVC.Services;

using Microsoft.AspNetCore.Mvc;

namespace HospitalFlowManagementSystem.MVC.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ILogger<DoctorController> _logger;
        private readonly ITransferService _trasferService;
        public DoctorController(ILogger<DoctorController> logger, ITransferService transferService)
        {
            _logger = logger;
            _trasferService = transferService;
        }
        public async Task<IActionResult> Index()
        {
            List<TransferDto> details = await _trasferService.GetDetails();

            PatientListModel patientList = new PatientListModel();
            if (details != null)
            {
                foreach (var detail in details) {
                    patientList.patients.Add(new TransferViewModel()
                    {
                        Name = detail.Name,
                        Age = detail.Age,
                        Address = detail.Address,
                        MobileNumber = detail.MobileNumber
                    });
                }
            }
            return View(patientList);
        }
    }
}
