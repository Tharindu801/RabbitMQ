using MicroRabbit.MVC.Models.DTO;

namespace MicroRabbit.MVC.Services
{
	public interface ITransferService
	{
		Task Transfer(TransferDto transferDto);
		Task<List<TransferDto>> GetDetails();

    }
}
