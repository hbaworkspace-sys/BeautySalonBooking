using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.WebApp.Interfaces.Common;
using BeautySalonBooking.WebApp.Interfaces.Service;
using BeautySalonBooking.WebApp.Models.Service;
using BeautySalonBooking.WebApp.Settings;
using Microsoft.Extensions.Options;

namespace BeautySalonBooking.WebApp.Services.Services
{
    public class ServiceAppService : IServiceAppService
    {
        private readonly IApiClient _apiClient;
        private readonly ApiSettings _settings;
        private readonly ILogger<ServiceAppService> _logger;

        public ServiceAppService(IApiClient apiClient, IOptions<ApiSettings> settings, ILogger<ServiceAppService> logger)
        {
            _apiClient = apiClient;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<List<ServiceDto>> GetAllAsync()
        {
            var response = await _apiClient.GetAsync<ApiResponse_New<List<ServiceDto>>>(_settings.Endpoints.Service.GetAll);
            return response?.Payload ?? new List<ServiceDto>();
        }

        public async Task<ServiceDto?> GetByIdAsync(long id)
        {
            var response = await _apiClient.GetAsync<ApiResponse_New<ServiceDto>>($"{_settings.Endpoints.Service.GetById}/{id}");
            return response?.Payload;
        }

        public async Task<long> CreateAsync(CreateServiceRequest request)
        {
            var response = await _apiClient.PostAsync<CreateServiceRequest, ApiResponse_New<long>>(_settings.Endpoints.Service.Create, request);
            if (response?.IsSuccess == true) return response.Payload;
            throw new Exception(response?.Message ?? "خطا در ایجاد سرویس");
        }

        public async Task<bool> UpdateAsync(UpdateServiceRequest request)
        {
            var response = await _apiClient.PutAsync<UpdateServiceRequest, ApiResponse_New<bool>>(_settings.Endpoints.Service.Update, request);
            return response?.IsSuccess == true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var response = await _apiClient.DeleteAsync<ApiResponse_New<bool>>($"{_settings.Endpoints.Service.Delete}/{id}");
            return response?.IsSuccess == true;
        }
    }
}
