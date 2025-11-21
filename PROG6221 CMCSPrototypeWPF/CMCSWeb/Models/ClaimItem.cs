using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCSWeb.Models
{
    public class ClaimItem
    {
        [Key]
        public int ClaimItemId { get; set; }

        // Link to parent claim
        [Required]
        public int ClaimId { get; set; }
        
        [ForeignKey("ClaimId")]
        public virtual Claim Claim { get; set; } = null!;

        // Module/Course name
        [Required]
        [StringLength(200)]
        public string Module { get; set; } = string.Empty;

        // Date of work (can be specific date or just month)
        [Required]
        public DateTime WorkDate { get; set; }

        // Number of hours worked
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Hours must be greater than 0")]
        public decimal Hours { get; set; }

        // Hourly rate
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Hourly rate must be greater than 0")]
        public decimal HourlyRate { get; set; }

        // Notes/description
        [StringLength(500)]
        public string? Notes { get; set; }

        // Calculated property (not stored, computed on the fly)
        [NotMapped]
        public decimal Amount => Hours * HourlyRate;
    }
}



