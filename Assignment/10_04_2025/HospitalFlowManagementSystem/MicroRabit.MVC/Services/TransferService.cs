using System.Text.Json.Serialization;

using MicroRabbit.MVC.Models.DTO;

using Newtonsoft.Json;

namespace MicroRabbit.MVC.Services
{
	public class TransferService : ITransferService
	{
		private readonly HttpClient _apiClient;
        private readonly string _receptionBaseUrl;
        private readonly string _doctorBaseUrl;
        public TransferService(HttpClient apiClient, IConfiguration configuration) {
			_apiClient = apiClient;
            _receptionBaseUrl = configuration["ApiSettings:ReceptionBaseUrl"];
            _doctorBaseUrl = configuration["ApiSettings:DoctorBaseUrl"];
        }
		public async Task Transfer(TransferDto transferDto)
		{
			var uri = $"{_receptionBaseUrl}api/ReceptionService";
			var transferContent = new StringContent(JsonConvert.SerializeObject(transferDto),
																System.Text.Encoding.UTF8, "application/json");
			var response = await _apiClient.PostAsync(uri, transferContent);
			response.EnsureSuccessStatusCode();
		}

		public async Task<List<TransferDto>> GetDetails()
		{
            var uri = $"{_doctorBaseUrl}api/Transfer"; // The URL to your TransferController's GET method
            var response = await _apiClient.GetStringAsync(uri);

            // Assuming that the response is a list of PatientLog objects, you might need to deserialize it into the proper type.
            // Adjust the type to whatever your API returns (in this case, a list of PatientLog).
            var transferLogs = JsonConvert.DeserializeObject<List<TransferDto>>(response);

            // You can map it to TransferDto or return the list directly, depending on your needs.
            // For simplicity, returning the list as-is.
            return transferLogs;
        }
	}
}
