# Suggested Git Commit Messages for CMCS Part 3

## Commit Message Format
Use conventional commit format: `type: description`

**Types:**
- `feat:` - New feature
- `fix:` - Bug fix
- `chore:` - Setup, configuration, dependencies
- `docs:` - Documentation
- `style:` - Code formatting
- `refactor:` - Code restructuring

---

## Suggested Commits (10+ commits)

### 1. Initial Setup
```
chore: initialize ASP.NET Core MVC project with EF Core and Identity
```
**Files:** Project file, appsettings.json, Program.cs

---

### 2. Database Models
```
feat: add Entity Framework models (Claim, ClaimItem, ApplicationUser)
```
**Files:** Models/Claim.cs, Models/ClaimItem.cs, Models/ApplicationUser.cs, Models/ClaimStatus.cs

---

### 3. Database Context
```
feat: configure ApplicationDbContext with EF Core relationships
```
**Files:** Data/ApplicationDbContext.cs

---

### 4. Identity Setup
```
feat: configure ASP.NET Identity with roles and seed demo users
```
**Files:** Data/SeedData.cs, Program.cs (Identity configuration)

---

### 5. Account Controller
```
feat: implement login/logout functionality with role-based redirect
```
**Files:** Controllers/AccountController.cs, Views/Account/Login.cshtml

---

### 6. Lecturer Claim Submission
```
feat: add lecturer claim submission form with multiple items
```
**Files:** Controllers/ClaimsController.cs, Views/Claims/Create.cshtml

---

### 7. Auto-Calculation
```
feat: implement real-time auto-calculation for claim totals (jQuery)
```
**Files:** wwwroot/js/claim-calculation.js, Views/Claims/Create.cshtml

---

### 8. Validation
```
feat: add client-side and server-side validation for claim submission
```
**Files:** Models/ClaimItem.cs (data annotations), wwwroot/js/claim-calculation.js, Controllers/ClaimsController.cs

---

### 9. Lecturer Views
```
feat: add lecturer views for claim list and details
```
**Files:** Views/Claims/Index.cshtml, Views/Claims/Details.cshtml

---

### 10. Coordinator Workflow
```
feat: implement coordinator approval workflow with validation
```
**Files:** Controllers/CoordinatorController.cs, Views/Coordinator/Index.cshtml, Views/Coordinator/Details.cshtml

---

### 11. Manager Workflow
```
feat: implement manager final approval workflow
```
**Files:** Controllers/ManagerController.cs, Views/Manager/Index.cshtml, Views/Manager/Details.cshtml

---

### 12. HR Features
```
feat: add HR views for approved claims with filtering
```
**Files:** Controllers/HRController.cs, Views/HR/Index.cshtml

---

### 13. HR Reporting
```
feat: implement HR reporting with summary by lecturer and month
```
**Files:** Controllers/HRController.cs (Report action), Views/HR/Report.cshtml

---

### 14. Lecturer Management
```
feat: add HR lecturer management (view and edit)
```
**Files:** Controllers/HRController.cs (Lecturers actions), Views/HR/Lecturers.cshtml, Views/HR/EditLecturer.cshtml

---

### 15. Layout and Styling
```
feat: add Bootstrap layout with role-based navigation
```
**Files:** Views/Shared/_Layout.cshtml, wwwroot/css/site.css

---

### 16. Home Page
```
feat: create home page with role-based dashboard links
```
**Files:** Controllers/HomeController.cs, Views/Home/Index.cshtml

---

### 17. Documentation
```
docs: add README with setup instructions and demo users
```
**Files:** README.md

---

### 18. PowerPoint Content
```
docs: create PowerPoint presentation outline and content
```
**Files:** Documentation/PowerPoint_Content.md

---

### 19. Feedback Document
```
docs: create lecturer feedback document template
```
**Files:** Documentation/Lecturer_Feedback_Document.md

---

## Example Git Workflow

```bash
# Initialize repository (if not already done)
git init

# Add all files
git add .

# Make commits following the messages above
git commit -m "chore: initialize ASP.NET Core MVC project with EF Core and Identity"
git commit -m "feat: add Entity Framework models (Claim, ClaimItem, ApplicationUser)"
# ... continue with other commits

# Add remote repository
git remote add origin https://github.com/yourusername/CMCS.git

# Push to GitHub
git push -u origin main
```

---

## Tips for Good Commits

1. **One feature per commit** - Don't mix multiple features
2. **Clear descriptions** - Explain what the commit does
3. **Logical grouping** - Group related files together
4. **Test before committing** - Ensure code works
5. **Meaningful messages** - Future you will thank you

---

## Minimum 10 Commits Required

You need at least 10 commits. The list above provides 19 suggestions. You can:
- Use all of them
- Combine some (e.g., combine validation with form submission)
- Add more as you make additional improvements

**Important:** Make sure each commit represents a meaningful change that you can explain during your presentation.



