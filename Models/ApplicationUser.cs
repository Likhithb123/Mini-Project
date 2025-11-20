using Microsoft.AspNetCore.Identity;

namespace InsuranceClaimService.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Role { get; set; }

        public ICollection<ClaimRequest>? Claims { get; set; }
    }
}
