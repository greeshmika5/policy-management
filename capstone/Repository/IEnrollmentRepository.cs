using capstone.Entities;

namespace capstone.Repository
{
    public interface IEnrollmentRepository
    {
        Task<PolicyEnrollment?> GetByIdAsync(int id);
        Task<IEnumerable<PolicyEnrollment>> GetByUserIdAsync(int userId);
        Task<IEnumerable<PolicyEnrollment>> GetAllAsync(string? status = null);
        Task<bool> ExistsAsync(int userId, int policyId);
        Task<PolicyEnrollment> CreateAsync(PolicyEnrollment enrollment);
        Task<PolicyEnrollment?> UpdateAsync(PolicyEnrollment enrollment);
    }
}
