using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Services.ProviderSer
{
    public interface IProviderService
    {
        Task<CreateProviderResponse> CreateProviderAsync(CreateProviderRequest request);
        Task<UpdateProviderResponse> UpdateProviderAsync(UpdateProviderRequest request);
        Task<DeleteProviderResponse> DeleteProviderAsync(DeleteProviderRequest request);

        Task<IEnumerable<Provider>> SearchProviderByNameAsync(string fullname);
        Task<IEnumerable<ProviderDto>> GetAllProvidersAsync();
        Task<ProviderDto?> GetProviderByIdAsync(int providerId);
    }
}
