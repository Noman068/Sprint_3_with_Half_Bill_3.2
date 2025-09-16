using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Repositories.AuditRepo
{
    public interface IAuditRepository
    {
        Task LogAuditinDBAsync(Audit audit);
    }
}
