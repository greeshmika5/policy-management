using capstone.Entities;

namespace capstone.Services
{
    public interface IEnrollmentService
    {
        Task<PolicyEnrollment?> RequestEnrollmentAsync(int userId, int policyId);
        Task<IEnumerable<PolicyEnrollment>> GetMyEnrollmentsAsync(int userId);
        Task<IEnumerable<PolicyEnrollment>> GetEnrollmentsForAdminAsync(string? status = null);
        Task<bool> ApproveAsync(int enrollmentId, int approvedByUserId);
        Task<bool> RejectAsync(int enrollmentId);
    }
}
