using CMCSWeb.Data;
using CMCSWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMCSWeb.Controllers
{
    [Authorize(Roles = "Lecturer")]
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ClaimsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Claims - List all claims for the logged-in lecturer
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var claims = await _context.Claims
                .Include(c => c.Items)
                .Where(c => c.LecturerId == user.Id)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return View(claims);
        }

        // GET: Claims/Create - Show form to create new claim
        public IActionResult Create()
        {
            var model = new CreateClaimViewModel
            {
                ClaimMonth = DateTime.Now.ToString("yyyy-MM")
            };
            return View(model);
        }

        // POST: Claims/Create - Save new claim
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateClaimViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return NotFound();

                // Calculate totals from items
                decimal totalHours = model.Items.Sum(i => i.Hours);
                decimal totalAmount = model.Items.Sum(i => i.Hours * i.HourlyRate);

                // Validate totals
                if (totalHours <= 0)
                {
                    ModelState.AddModelError("", "Total hours must be greater than 0.");
                    return View(model);
                }

                // Create claim
                var claim = new Claim
                {
                    LecturerId = user.Id,
                    ClaimMonth = model.ClaimMonth,
                    TotalHours = totalHours,
                    TotalAmount = totalAmount,
                    Status = ClaimStatus.Submitted,
                    CreatedDate = DateTime.Now
                };

                _context.Claims.Add(claim);
                await _context.SaveChangesAsync();

                // Add claim items
                foreach (var item in model.Items)
                {
                    var claimItem = new ClaimItem
                    {
                        ClaimId = claim.ClaimId,
                        Module = item.Module,
                        WorkDate = item.WorkDate,
                        Hours = item.Hours,
                        HourlyRate = item.HourlyRate,
                        Notes = item.Notes
                    };
                    _context.ClaimItems.Add(claimItem);
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Claim submitted successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Claims/Details/5 - View claim details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var claim = await _context.Claims
                .Include(c => c.Items)
                .Include(c => c.Lecturer)
                .FirstOrDefaultAsync(c => c.ClaimId == id && c.LecturerId == user.Id);

            if (claim == null) return NotFound();

            return View(claim);
        }
    }

    // ViewModel for creating a claim
    public class CreateClaimViewModel
    {
        [Required(ErrorMessage = "Claim month is required")]
        [Display(Name = "Claim Month")]
        public string ClaimMonth { get; set; } = string.Empty;

        [Required(ErrorMessage = "At least one claim item is required")]
        [MinLength(1, ErrorMessage = "At least one claim item is required")]
        public List<ClaimItemViewModel> Items { get; set; } = new List<ClaimItemViewModel> { new ClaimItemViewModel() };
    }

    public class ClaimItemViewModel
    {
        [Required(ErrorMessage = "Module is required")]
        [StringLength(200)]
        [Display(Name = "Module/Course")]
        public string Module { get; set; } = string.Empty;

        [Required(ErrorMessage = "Work date is required")]
        [Display(Name = "Work Date")]
        [DataType(DataType.Date)]
        public DateTime WorkDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Hours is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Hours must be greater than 0")]
        [Display(Name = "Hours Worked")]
        public decimal Hours { get; set; }

        [Required(ErrorMessage = "Hourly rate is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Hourly rate must be greater than 0")]
        [Display(Name = "Hourly Rate")]
        public decimal HourlyRate { get; set; }

        [StringLength(500)]
        [Display(Name = "Notes/Description")]
        public string? Notes { get; set; }
    }
}



