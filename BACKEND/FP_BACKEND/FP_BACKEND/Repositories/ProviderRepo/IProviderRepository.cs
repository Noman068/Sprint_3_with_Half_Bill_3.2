using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Repositories.ProviderRepo
{
    public interface IProviderRepository
    {

        Task<IEnumerable<ProviderDto>> GetAllProvidersAsync();
        Task<ProviderDto?> GetProviderByIdAsync(int providerId);

        Task<IEnumerable<Provider>> SearchProviderByNameAsync(string fullname);
        Task<CreateProviderResponse> CreateProviderAsync(CreateProviderRequest request);
        Task<UpdateProviderResponse> UpdateProviderAsync(UpdateProviderRequest request);
        Task<DeleteProviderResponse> DeleteProviderAsync(DeleteProviderRequest request);

    }
}
