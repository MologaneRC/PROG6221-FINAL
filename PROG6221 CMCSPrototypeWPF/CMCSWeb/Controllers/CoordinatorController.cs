using CMCSWeb.Data;
using CMCSWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMCSWeb.Controllers
{
    [Authorize(Roles = "ProgrammeCoordinator")]
    public class CoordinatorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CoordinatorController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Coordinator - List pending claims
        public async Task<IActionResult> Index()
        {
            // Show claims that are Submitted or UnderReview
            var claims = await _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.Items)
                .Where(c => c.Status == ClaimStatus.Submitted || c.Status == ClaimStatus.UnderReview)
                .OrderBy(c => c.CreatedDate)
                .ToListAsync();

            return View(claims);
        }

        // GET: Coordinator/Details/5 - View claim details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var claim = await _context.Claims
                .Include(c => c.Items)
                .Include(c => c.Lecturer)
                .FirstOrDefaultAsync(c => c.ClaimId == id);

            if (claim == null) return NotFound();

            return View(claim);
        }

        // POST: Coordinator/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            // Validate claim can be approved
            if (claim.Status != ClaimStatus.Submitted && claim.Status != ClaimStatus.UnderReview)
            {
                TempData["ErrorMessage"] = "Only submitted claims can be approved.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Validate against criteria (simple rules)
            var validationResult = ValidateClaim(claim);
            if (!validationResult.IsValid)
            {
                TempData["ErrorMessage"] = validationResult.ErrorMessage;
                return RedirectToAction(nameof(Details), new { id });
            }

            var user = await _userManager.GetUserAsync(User);
            claim.Status = ClaimStatus.ApprovedByCoordinator;
            claim.ApprovedByCoordinatorId = user?.Id;
            claim.ApprovedByCoordinatorDate = DateTime.Now;
            claim.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Claim approved successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Coordinator/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string? rejectionReason)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            if (claim.Status != ClaimStatus.Submitted && claim.Status != ClaimStatus.UnderReview)
            {
                TempData["ErrorMessage"] = "Only submitted claims can be rejected.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var user = await _userManager.GetUserAsync(User);
            claim.Status = ClaimStatus.RejectedByCoordinator;
            claim.RejectedById = user?.Id;
            claim.RejectedDate = DateTime.Now;
            claim.RejectionReason = rejectionReason ?? "Rejected by Programme Coordinator";
            claim.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Claim rejected.";
            return RedirectToAction(nameof(Index));
        }

        // Simple validation rules
        private ValidationResult ValidateClaim(Claim claim)
        {
            // Load items if not loaded
            if (!_context.Entry(claim).Collection(c => c.Items).IsLoaded)
            {
                _context.Entry(claim).Collection(c => c.Items).Load();
            }

            // Rule 1: Total hours should not exceed 200 per month (reasonable limit)
            if (claim.TotalHours > 200)
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Total hours exceed maximum limit of 200 hours per month."
                };
            }

            // Rule 2: Hourly rate should be positive
            if (claim.Items.Any(i => i.HourlyRate <= 0))
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "All hourly rates must be greater than 0."
                };
            }

            // Rule 3: Hours should be positive
            if (claim.Items.Any(i => i.Hours <= 0))
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "All hours must be greater than 0."
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private class ValidationResult
        {
            public bool IsValid { get; set; }
            public string ErrorMessage { get; set; } = string.Empty;
        }
    }
}



