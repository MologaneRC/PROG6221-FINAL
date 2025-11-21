using CMCSWeb.Data;
using CMCSWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMCSWeb.Controllers
{
    [Authorize(Roles = "AcademicManager")]
    public class ManagerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ManagerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Manager - List claims approved by coordinator
        public async Task<IActionResult> Index()
        {
            // Show claims that coordinator approved, waiting for manager approval
            var claims = await _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.Items)
                .Where(c => c.Status == ClaimStatus.ApprovedByCoordinator)
                .OrderBy(c => c.ApprovedByCoordinatorDate)
                .ToListAsync();

            return View(claims);
        }

        // GET: Manager/Details/5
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

        // POST: Manager/Approve/5 - Final approval
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            if (claim.Status != ClaimStatus.ApprovedByCoordinator)
            {
                TempData["ErrorMessage"] = "Only coordinator-approved claims can be approved.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var user = await _userManager.GetUserAsync(User);
            claim.Status = ClaimStatus.Approved;
            claim.ApprovedByManagerId = user?.Id;
            claim.ApprovedByManagerDate = DateTime.Now;
            claim.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Claim approved successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Manager/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string? rejectionReason)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            if (claim.Status != ClaimStatus.ApprovedByCoordinator)
            {
                TempData["ErrorMessage"] = "Only coordinator-approved claims can be rejected.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var user = await _userManager.GetUserAsync(User);
            claim.Status = ClaimStatus.Rejected;
            claim.RejectedById = user?.Id;
            claim.RejectedDate = DateTime.Now;
            claim.RejectionReason = rejectionReason ?? "Rejected by Academic Manager";
            claim.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Claim rejected.";
            return RedirectToAction(nameof(Index));
        }
    }
}



