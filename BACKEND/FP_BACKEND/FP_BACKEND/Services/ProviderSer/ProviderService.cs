using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Repositories.ProviderRepo;

namespace FP_BACKEND.Services.ProviderSer
{
    public class ProviderService : IProviderService
    {
        private readonly IProviderRepository _repo;

        public ProviderService(IProviderRepository repo)
        {
            _repo = repo;
        }

        public async Task<CreateProviderResponse> CreateProviderAsync(CreateProviderRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName) ||
                string.IsNullOrWhiteSpace(request.LastName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Phone) ||
                string.IsNullOrWhiteSpace(request.EmergencyPhone))
            {
                return new CreateProviderResponse
                {
                    Success = false,
                    Message = "All fields are required."
                };
            }

            return await _repo.CreateProviderAsync(request);
        }

        public async Task<UpdateProviderResponse> UpdateProviderAsync(UpdateProviderRequest request)
        {
            if (request.ProviderId <= 0)
            {
                return new UpdateProviderResponse
                {
                    Success = false,
                    Message = "Invalid ProviderId."
                };
            }

            return await _repo.UpdateProviderAsync(request);
        }

        public async Task<DeleteProviderResponse> DeleteProviderAsync(DeleteProviderRequest request)
        {
            if (request.ProviderId <= 0)
            {
                return new DeleteProviderResponse
                {
                    Success = false,
                    Message = "Invalid ProviderId."
                };
            }

            return await _repo.DeleteProviderAsync(request);
        }

        public async Task<IEnumerable<Provider>> SearchProviderByNameAsync(string fullname)
        {
            if (string.IsNullOrWhiteSpace(fullname))
            {
                return new List<Provider>();
            }

            return await _repo.SearchProviderByNameAsync(fullname);
        }

        public async Task<IEnumerable<ProviderDto>> GetAllProvidersAsync()
        {
            return await _repo.GetAllProvidersAsync();
        }

        public async Task<ProviderDto?> GetProviderByIdAsync(int providerId)
        {
            if (providerId <= 0) return null;
            return await _repo.GetProviderByIdAsync(providerId);
        }
    }
}
