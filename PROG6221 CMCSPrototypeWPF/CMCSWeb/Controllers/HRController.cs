using System.Linq;
using CMCSWeb.Data;
using CMCSWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMCSWeb.Controllers
{
    [Authorize(Roles = "HR")]
    public class HRController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HRController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: HR - Dashboard with approved claims
        public async Task<IActionResult> Index(string? monthFilter, string? lecturerFilter)
        {
            // Get only approved claims
            var query = _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.Items)
                .Where(c => c.Status == ClaimStatus.Approved)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(monthFilter))
            {
                query = query.Where(c => c.ClaimMonth == monthFilter);
            }

            if (!string.IsNullOrEmpty(lecturerFilter))
            {
                query = query.Where(c => c.Lecturer.FullName.Contains(lecturerFilter) || 
                                         c.Lecturer.Email.Contains(lecturerFilter));
            }

            var claims = await query.OrderByDescending(c => c.ApprovedByManagerDate).ToListAsync();

            // Get unique months and lecturers for filter dropdowns
            var approvedClaims = await _context.Claims
                .Where(c => c.Status == ClaimStatus.Approved)
                .ToListAsync();
            
            ViewBag.Months = approvedClaims
                .Select(c => c.ClaimMonth)
                .Distinct()
                .OrderByDescending(m => m)
                .ToList();

            var lecturerIds = approvedClaims.Select(c => c.LecturerId).Distinct().ToList();
            var lecturers = await _context.Users
                .Where(u => lecturerIds.Contains(u.Id))
                .ToListAsync();
            
            ViewBag.Lecturers = lecturers
                .Select(u => u.FullName)
                .Distinct()
                .ToList();

            ViewBag.MonthFilter = monthFilter;
            ViewBag.LecturerFilter = lecturerFilter;

            return View(claims);
        }

        // GET: HR/Report - Generate summary report
        public async Task<IActionResult> Report(string? monthFilter)
        {
            var query = _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.Items)
                .Where(c => c.Status == ClaimStatus.Approved)
                .AsQueryable();

            if (!string.IsNullOrEmpty(monthFilter))
            {
                query = query.Where(c => c.ClaimMonth == monthFilter);
            }

            var claims = await query.OrderBy(c => c.Lecturer.FullName).ThenBy(c => c.ClaimMonth).ToListAsync();

            // Get unique months for filter dropdown
            var allApprovedClaims = await _context.Claims
                .Where(c => c.Status == ClaimStatus.Approved)
                .ToListAsync();
            
            ViewBag.Months = allApprovedClaims
                .Select(c => c.ClaimMonth)
                .Distinct()
                .OrderByDescending(m => m)
                .ToList();

            // Group by lecturer and month for summary
            var summary = claims
                .GroupBy(c => new { c.Lecturer.FullName, c.ClaimMonth })
                .Select(g => new ReportSummaryViewModel
                {
                    LecturerName = g.Key.FullName,
                    Month = g.Key.ClaimMonth,
                    TotalHours = g.Sum(c => c.TotalHours),
                    TotalAmount = g.Sum(c => c.TotalAmount),
                    ClaimCount = g.Count()
                })
                .ToList();

            ViewBag.MonthFilter = monthFilter;
            return View(summary);
        }

        // GET: HR/Lecturers - Manage lecturer information
        public async Task<IActionResult> Lecturers()
        {
            // Get all users with Lecturer role
            var lecturers = await _userManager.GetUsersInRoleAsync("Lecturer");
            return View(lecturers);
        }

        // GET: HR/EditLecturer/id - Edit lecturer details
        public async Task<IActionResult> EditLecturer(string? id)
        {
            if (id == null) return NotFound();

            var lecturer = await _userManager.FindByIdAsync(id);
            if (lecturer == null) return NotFound();

            // Check if user is a lecturer
            var isLecturer = await _userManager.IsInRoleAsync(lecturer, "Lecturer");
            if (!isLecturer) return NotFound();

            return View(lecturer);
        }

        // POST: HR/EditLecturer/id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditLecturer(string id, ApplicationUser model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var lecturer = await _userManager.FindByIdAsync(id);
                if (lecturer == null) return NotFound();

                // Update properties
                lecturer.FullName = model.FullName;
                lecturer.Email = model.Email;
                lecturer.UserName = model.Email; // Keep username in sync
                lecturer.PhoneNumber = model.PhoneNumber;
                lecturer.ContactNumber = model.ContactNumber;

                var result = await _userManager.UpdateAsync(lecturer);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Lecturer information updated successfully!";
                    return RedirectToAction(nameof(Lecturers));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View(model);
        }
    }

    // ViewModel for report summary
    public class ReportSummaryViewModel
    {
        public string LecturerName { get; set; } = string.Empty;
        public string Month { get; set; } = string.Empty;
        public decimal TotalHours { get; set; }
        public decimal TotalAmount { get; set; }
        public int ClaimCount { get; set; }
    }
}

