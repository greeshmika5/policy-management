using capstone.Data;

namespace capstone.Repository
{
    using capstone.Entities;
    using capstone.Services;
    using Microsoft.EntityFrameworkCore;

    public class PolicyRepository : IPolicyRepository
    {
        private readonly CapstoneDbContext _dbContext;

        public PolicyRepository(CapstoneDbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }

        public async Task<IEnumerable<Policy>> GetPolicies()
        {
            return await this._dbContext.Policies.ToListAsync();
        }

        public async Task<Policy?> GetPolicyById(int id)
        {
            return await this._dbContext.Policies.FindAsync(id);
        }

        public async Task<IEnumerable<Policy>> SearchPolicies(int minAmount, int maxAmount)
        {
            var filteredPolicies = await this._dbContext.Policies
                .Where(p => p.PremiumAmount >= minAmount && p.PremiumAmount <= maxAmount)
                .ToListAsync();
            return filteredPolicies;
        }

        public async Task<IEnumerable<Policy>> GetPoliciesByStatus(bool isActive)
        {
            var filteredPolicies = await this._dbContext.Policies
                .Where(p => p.IsActive == isActive)
                .ToListAsync();
            return filteredPolicies;
        }

        public async Task<Policy> CreatePolicy(Policy policy)
        {
            this._dbContext.Policies.Add(policy);
            await this._dbContext.SaveChangesAsync();
            return policy;
        }

        public async Task<Policy> UpdatePolicy(Policy policy)
        {
            this._dbContext.Policies.Update(policy);
            await this._dbContext.SaveChangesAsync();
            return policy;
        }

        public async Task<Policy?> UpdateStatusAsync(int id, bool isActive)
        {
            var policy = await this._dbContext.Policies.FindAsync(id);
            if (policy == null) return null;
            policy.IsActive = isActive;
            policy.UpdatedAt = DateTime.UtcNow;
            this._dbContext.Policies.Update(policy);
            await this._dbContext.SaveChangesAsync();
            return policy;
        }
    }
}   