using System.Diagnostics;

using MicroRabbit.MVC.Models;
using MicroRabbit.MVC.Models.DTO;
using MicroRabbit.MVC.Services;

using Microsoft.AspNetCore.Mvc;

namespace MicroRabbit.MVC.Controllers
{
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;
		private readonly ITransferService _trasferService;
		public HomeController(ILogger<HomeController> logger, ITransferService transferService)
		{
			_logger = logger;
			_trasferService = transferService;
		}

		public IActionResult Index()
		{
			return View();
		}

		public IActionResult Privacy()
		{
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}

		[HttpPost]
		public async Task<IActionResult> Transfer(TransferViewModel model)
		{
			TransferDto transferDto = new TransferDto()
			{
				Name = model.Name,
				Age = model.Age,
				Address = model.Address,
				MobileNumber = model.MobileNumber
			};

			await _trasferService.Transfer(transferDto);

			return View("Index");
		}

	}
}
