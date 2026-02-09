using capstone.Entities;

namespace capstone.Services
{

    public interface IPolicyService
    {
        Task<IEnumerable<Policy>> GetPolicies();
        Task<Policy?> GetPolicyById(int id);
        Task<IEnumerable<Policy>> SearchPolicies(int minAmount, int maxAmount);
        Task<IEnumerable<Policy>> GetPoliciesByStatus(bool isActive);
        Task<Policy> CreatePolicy(Policy policy);
        Task<Policy?> UpdatePolicy(int id, Policy policy);
        Task<Policy?> UpdatePolicyStatusAsync(int id, bool isActive);
    }
}