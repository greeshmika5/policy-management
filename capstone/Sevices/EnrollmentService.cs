using capstone.Entities;
using capstone.Repository;

namespace capstone.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IPolicyRepository _policyRepository;

        public EnrollmentService(IEnrollmentRepository enrollmentRepository, IPolicyRepository policyRepository)
        {
            _enrollmentRepository = enrollmentRepository;
            _policyRepository = policyRepository;
        }

        public async Task<PolicyEnrollment?> RequestEnrollmentAsync(int userId, int policyId)
        {
            if (await _enrollmentRepository.ExistsAsync(userId, policyId))
                return null;

            var policy = await _policyRepository.GetPolicyById(policyId);
            if (policy == null || !policy.IsActive)
                return null;

            var enrollment = new PolicyEnrollment
            {
                UserId = userId,
                PolicyId = policyId,
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };
            return await _enrollmentRepository.CreateAsync(enrollment);
        }

        public async Task<IEnumerable<PolicyEnrollment>> GetMyEnrollmentsAsync(int userId)
        {
            return await _enrollmentRepository.GetByUserIdAsync(userId);
        }

        public async Task<IEnumerable<PolicyEnrollment>> GetEnrollmentsForAdminAsync(string? status = null)
        {
            return await _enrollmentRepository.GetAllAsync(status ?? "Pending");
        }

        public async Task<bool> ApproveAsync(int enrollmentId, int approvedByUserId)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(enrollmentId);
            if (enrollment == null || enrollment.Status != "Pending")
                return false;

            enrollment.Status = "Approved";
            enrollment.ApprovedAt = DateTime.UtcNow;
            enrollment.ApprovedBy = approvedByUserId;
            await _enrollmentRepository.UpdateAsync(enrollment);
            return true;
        }

        public async Task<bool> RejectAsync(int enrollmentId)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(enrollmentId);
            if (enrollment == null || enrollment.Status != "Pending")
                return false;

            enrollment.Status = "Rejected";
            enrollment.ApprovedAt = DateTime.UtcNow;
            await _enrollmentRepository.UpdateAsync(enrollment);
            return true;
        }
    }
}
