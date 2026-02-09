using capstone.Data;
using capstone.Entities;
using Microsoft.EntityFrameworkCore;

namespace capstone.Repository
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly CapstoneDbContext _context;

        public EnrollmentRepository(CapstoneDbContext context)
        {
            _context = context;
        }

        public async Task<PolicyEnrollment?> GetByIdAsync(int id)
        {
            return await _context.PolicyEnrollments
                .Include(e => e.Policy)
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<PolicyEnrollment>> GetByUserIdAsync(int userId)
        {
            return await _context.PolicyEnrollments
                .Include(e => e.Policy)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.RequestedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<PolicyEnrollment>> GetAllAsync(string? status = null)
        {
            var query = _context.PolicyEnrollments
                .Include(e => e.Policy)
                .Include(e => e.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(e => e.Status == status);

            return await query.OrderByDescending(e => e.RequestedAt).ToListAsync();
        }

        public async Task<bool> ExistsAsync(int userId, int policyId)
        {
            return await _context.PolicyEnrollments
                .AnyAsync(e => e.UserId == userId && e.PolicyId == policyId);
        }

        public async Task<PolicyEnrollment> CreateAsync(PolicyEnrollment enrollment)
        {
            _context.PolicyEnrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<PolicyEnrollment?> UpdateAsync(PolicyEnrollment enrollment)
        {
            _context.PolicyEnrollments.Update(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }
    }
}
