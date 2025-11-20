using InsuranceClaimService.Models;

namespace InsuranceClaimService.Repositories
{
    public interface IClaimRepository
    {
        Task<IEnumerable<ClaimRequest>> GetAllAsync();
        Task<IEnumerable<ClaimRequest>> GetByUserIdAsync(string userId);
        Task<ClaimRequest?> GetByIdAsync(int id);
        Task AddAsync(ClaimRequest claim);
        Task UpdateAsync(ClaimRequest claim);
        Task DeleteAsync(ClaimRequest claim);
    }
}
