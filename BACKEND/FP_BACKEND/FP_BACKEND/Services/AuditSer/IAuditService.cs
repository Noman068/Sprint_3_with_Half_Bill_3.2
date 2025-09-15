using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Services.AuditSer
{
    public interface IAuditService
    {
        Task LogAuditAsync(Audit audit);
       

    }
}
