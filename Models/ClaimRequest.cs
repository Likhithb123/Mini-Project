using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceClaimService.Models
{
    public class ClaimRequest
    {

        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string PolicyNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string ClaimType { get; set; }

        [Required]
        [StringLength(250)]
        public string Description { get; set; }

        [Required]
        [Range(100, 1000000)]
        public decimal ClaimAmount { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "New";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public string AgentId { get; set; }

        [ForeignKey("AgentId")]
        public ApplicationUser? Agent { get; set; }
    }
}
