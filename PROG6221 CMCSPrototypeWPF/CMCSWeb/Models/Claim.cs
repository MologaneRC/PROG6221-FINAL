using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCSWeb.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        // Link to the lecturer who submitted this claim
        [Required]
        public string LecturerId { get; set; } = string.Empty;
        
        [ForeignKey("LecturerId")]
        public virtual ApplicationUser Lecturer { get; set; } = null!;

        // Claim period (format: YYYY-MM)
        [Required]
        [StringLength(7)]
        public string ClaimMonth { get; set; } = string.Empty;

        // Total hours and amount (calculated from items)
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalHours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // Status workflow
        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;

        // Approval tracking
        public string? ApprovedByCoordinatorId { get; set; }
        public DateTime? ApprovedByCoordinatorDate { get; set; }
        
        public string? ApprovedByManagerId { get; set; }
        public DateTime? ApprovedByManagerDate { get; set; }
        
        public string? RejectedById { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string? RejectionReason { get; set; }

        // Timestamps
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }

        // Navigation property for claim items
        public virtual ICollection<ClaimItem> Items { get; set; } = new List<ClaimItem>();
    }
}



