namespace CMCSWeb.Models
{
    // Status enum for claim workflow
    public enum ClaimStatus
    {
        Submitted = 0,              // Initial status when lecturer submits
        UnderReview = 1,            // Coordinator is reviewing
        ApprovedByCoordinator = 2,  // Coordinator approved, waiting for manager
        RejectedByCoordinator = 3,  // Coordinator rejected
        Approved = 4,               // Final approval by manager
        Rejected = 5                // Final rejection
    }
}



