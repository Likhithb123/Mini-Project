using InsuranceClaimService.Models;

namespace InsuranceClaimService.Services
{
    public interface IClaimService
    {
        Task<IEnumerable<ClaimRequest>> GetAllClaimsAsync();
        Task<IEnumerable<ClaimRequest>> GetClaimsByUserAsync(string userId);
        Task<ClaimRequest?> GetClaimAsync(int id);
        Task SubmitClaimAsync(ClaimRequest claim, string userId);
        Task UpdateClaimStatusAsync(int id, string status);
        Task DeleteClaimAsync(int id);
    }
}
