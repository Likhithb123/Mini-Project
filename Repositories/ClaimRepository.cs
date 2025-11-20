using InsuranceClaimService.Models;
using Microsoft.EntityFrameworkCore;

namespace InsuranceClaimService.Repositories
{
    public class ClaimRepository : IClaimRepository
    {
        private readonly AppDbContext _context;

        public ClaimRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ClaimRequest>> GetAllAsync()
        {
            return await _context.Claims.Include(c => c.Agent).ToListAsync();
        }

        public async Task<IEnumerable<ClaimRequest>> GetByUserIdAsync(string userId)
        {
            return await _context.Claims
                .Where(c => c.AgentId == userId)
                .Include(c => c.Agent)
                .ToListAsync();
        }

        public async Task<ClaimRequest?> GetByIdAsync(int id)
        {
            return await _context.Claims.FindAsync(id);
        }

        public async Task AddAsync(ClaimRequest claim)
        {
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ClaimRequest claim)
        {
            _context.Claims.Update(claim);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(ClaimRequest claim)
        {
            _context.Claims.Remove(claim);
            await _context.SaveChangesAsync();
        }
    }
}
