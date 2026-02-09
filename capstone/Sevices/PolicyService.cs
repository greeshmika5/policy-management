using capstone.Entities;
using capstone.Repository;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace capstone.Services
{
    public class PolicyService : IPolicyService
    {
        private readonly IPolicyRepository PolicyRepository;

        public PolicyService(IPolicyRepository policyRepository)
        {
            this.PolicyRepository = policyRepository;
        }
        public async Task<IEnumerable<Policy>> GetPolicies()
        {
            return await this.PolicyRepository.GetPolicies();
        }

        public async Task<Policy?> GetPolicyById(int id)
        {
            return await this.PolicyRepository.GetPolicyById(id);
        }

        public Task<IEnumerable<Policy>> SearchPolicies(int minAmount, int maxAmount)
        {
            var filteredPolicies = this.PolicyRepository.SearchPolicies(minAmount, maxAmount);
            return filteredPolicies;    
        }

        public Task<IEnumerable<Policy>> GetPoliciesByStatus(bool isActive)
        {
            var filteredPolicies = this.PolicyRepository.GetPoliciesByStatus(isActive);
            return filteredPolicies;

        }

        public async Task<Policy> CreatePolicy(Policy policy)
        {
            var createdPolicy = await this.PolicyRepository.CreatePolicy(policy);
            return createdPolicy;
        }
        
        public async Task<Policy?> UpdatePolicy(int id, Policy policy)
        {
            var existingPolicy = await this.PolicyRepository.GetPolicyById(id);
            if (existingPolicy == null)
            {
                return null;
            }

            existingPolicy.Name = policy.Name;
            existingPolicy.Description = policy.Description;
            existingPolicy.IsActive = policy.IsActive;
            existingPolicy.PremiumAmount = policy.PremiumAmount;

            var updatedPolicy = await this.PolicyRepository.UpdatePolicy(existingPolicy);
            return updatedPolicy;
        }

        public async Task<Policy?> UpdatePolicyStatusAsync(int id, bool isActive)
        {
            return await this.PolicyRepository.UpdateStatusAsync(id, isActive);
        }
    }
}