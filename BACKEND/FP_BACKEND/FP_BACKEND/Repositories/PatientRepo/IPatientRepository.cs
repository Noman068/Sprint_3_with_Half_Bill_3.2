using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Repositories.PatientRepo
{
    public interface IPatientRepository
    {

        Task<CreatePatientResponse> CreatePatientAsync(CreatePatientRequest request);
        Task<UpdatePatientResponse> UpdatePatientAsync(UpdatePatientRequest request);
        Task<IEnumerable<Patient>> GetAllPatientsAsync();
        Task<IEnumerable<Patient>> SearchPatientByNameAsync(string fullname);
        Task<DeletePatientResponse> DeletePatientAsync(DeletePatientRequest request);

    }
}
