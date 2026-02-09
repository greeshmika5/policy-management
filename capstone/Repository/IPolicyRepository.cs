using capstone.Entities;

namespace capstone.Repository
{
    public interface IPolicyRepository
    {
        Task<IEnumerable<Policy>> GetPolicies();
        Task<IEnumerable<Policy>> SearchPolicies(int minAmount, int maxAmount);
        Task<IEnumerable<Policy>> GetPoliciesByStatus(bool isActive);
        Task<Policy?> GetPolicyById(int id);
        Task<Policy> CreatePolicy(Policy policy);
        Task<Policy> UpdatePolicy(Policy policy);
        Task<Policy?> UpdateStatusAsync(int id, bool isActive);
    }
}