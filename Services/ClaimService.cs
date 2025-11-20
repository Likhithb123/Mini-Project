using InsuranceClaimService.Models;
using InsuranceClaimService.Repositories;
using InsuranceClaimService.Services;

public class ClaimService : IClaimService
{
    private readonly IClaimRepository _repository;

    public ClaimService(IClaimRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ClaimRequest>> GetAllClaimsAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<IEnumerable<ClaimRequest>> GetClaimsByUserAsync(string userId)
    {
        return await _repository.GetByUserIdAsync(userId);
    }

    public async Task<ClaimRequest?> GetClaimAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task SubmitClaimAsync(ClaimRequest claim, string userId)
    {
        claim.AgentId = userId;
        claim.Status = "New";
        await _repository.AddAsync(claim);
    }

    public async Task UpdateClaimStatusAsync(int id, string status)
    {
        var claim = await _repository.GetByIdAsync(id);
        if (claim != null)
        {
            claim.Status = status;
            await _repository.UpdateAsync(claim);
        }
    }

    public async Task DeleteClaimAsync(int id)
    {
        var claim = await _repository.GetByIdAsync(id);
        if (claim != null)
        {
            await _repository.DeleteAsync(claim);
        }
    }
}
