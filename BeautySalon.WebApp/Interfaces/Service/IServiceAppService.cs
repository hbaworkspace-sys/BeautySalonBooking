using BeautySalonBooking.WebApp.Models.Service;


namespace BeautySalonBooking.WebApp.Interfaces.Service
{
    public interface IServiceAppService
    {
        Task<List<ServiceDto>> GetAllAsync();
        Task<ServiceDto?> GetByIdAsync(long id);
        Task<long> CreateAsync(CreateServiceRequest request);
        Task<bool> UpdateAsync(UpdateServiceRequest request);
        Task<bool> DeleteAsync(long id);
    }
}
