using InsuranceClaimService.Models;
using InsuranceClaimService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceClaimService.Controllers
{
    [Authorize]
    public class ClaimsController : Controller
    {
        private readonly IClaimService _claimService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ClaimsController(IClaimService claimService, UserManager<ApplicationUser> userManager)
        {
            _claimService = claimService;
            _userManager = userManager;
        }

        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> MyClaims()
        {
            var user = await _userManager.GetUserAsync(User);
            var claims = await _claimService.GetClaimsByUserAsync(user.Id);
            return View(claims);
        }

        [Authorize(Roles = "Agent")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> Create(ClaimRequest claim)
        {
            var user = await _userManager.GetUserAsync(User);
            await _claimService.SubmitClaimAsync(claim, user.Id);
            return RedirectToAction("MyClaims");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AllClaims()
        {
            var claims = await _claimService.GetAllClaimsAsync();
            return View(claims);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            await _claimService.UpdateClaimStatusAsync(id, status);
            return RedirectToAction("AllClaims");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _claimService.DeleteClaimAsync(id);
            return RedirectToAction("AllClaims");
        }
    }
}
