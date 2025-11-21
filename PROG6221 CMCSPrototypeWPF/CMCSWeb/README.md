# Contract Monthly Claim System (CMCS)

ASP.NET Core MVC web application for managing monthly claims submitted by Independent Contractor (IC) lecturers.

## Features

### Lecturer Role
- Submit monthly claims with multiple claim items
- Automatic calculation of total hours and payment amount (client-side and server-side)
- View submitted claims and their status
- Client-side validation for hours and rates

### Programme Coordinator Role
- View pending claims submitted by lecturers
- Review claim details
- Approve or reject claims
- Validation against predefined criteria (max hours, positive rates)

### Academic Manager Role
- View claims approved by coordinators
- Final approval of claims
- Reject claims if needed

### HR Role
- View all approved claims
- Filter claims by month and lecturer
- Generate summary reports (grouped by lecturer and month)
- Manage lecturer information (CRUD operations)

## Technology Stack

- **Framework**: ASP.NET Core MVC 8.0
- **Database**: SQL Server (LocalDB)
- **ORM**: Entity Framework Core
- **Authentication**: ASP.NET Identity
- **Frontend**: Razor Views, Bootstrap 5, jQuery
- **Validation**: jQuery Validation (client-side) + Data Annotations (server-side)

## Setup Instructions

1. **Restore NuGet Packages**
   ```bash
   dotnet restore
   ```

2. **Install Client-Side Libraries** (Bootstrap, jQuery)
   ```bash
   dotnet tool install -g Microsoft.Web.LibraryManager.Cli
   libman restore
   ```
   Or manually download and place in `wwwroot/lib/`:
   - Bootstrap 5.3.2
   - jQuery 3.7.1
   - jQuery Validation 1.20.0
   - jQuery Validation Unobtrusive 4.0.0

3. **Update Connection String** (if needed)
   - Edit `appsettings.json`
   - Default uses LocalDB: `(localdb)\mssqllocaldb`

4. **Run the Application**
   ```bash
   dotnet run
   ```
   Or use Visual Studio: Press F5

5. **Database will be created automatically** on first run with seeded roles and demo users.

## Demo Users

- **Lecturer**: lecturer@cmcs.com / Lecturer123!
- **Coordinator**: coordinator@cmcs.com / Coord123!
- **Manager**: manager@cmcs.com / Manager123!
- **HR**: hr@cmcs.com / HR123!

## Project Structure

```
CMCSWeb/
├── Controllers/          # MVC Controllers
│   ├── AccountController.cs
│   ├── ClaimsController.cs
│   ├── CoordinatorController.cs
│   ├── ManagerController.cs
│   └── HRController.cs
├── Data/                # DbContext and Seed Data
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs
├── Models/              # Entity Models
│   ├── ApplicationUser.cs
│   ├── Claim.cs
│   ├── ClaimItem.cs
│   └── ClaimStatus.cs
├── Views/               # Razor Views
│   ├── Claims/
│   ├── Coordinator/
│   ├── Manager/
│   └── HR/
└── wwwroot/             # Static Files
    ├── js/
    │   └── claim-calculation.js  # Auto-calculation script
    └── css/
        └── site.css
```

## Key Features Implementation

### Auto-Calculation
- Implemented in `wwwroot/js/claim-calculation.js`
- Calculates item amount (hours × rate) as user types
- Updates total hours and total amount automatically
- Validates on client-side before submission

### Role-Based Authorization
- Uses `[Authorize(Roles = "...")]` attributes on controllers
- Roles: Lecturer, ProgrammeCoordinator, AcademicManager, HR
- Seeded automatically on first run

### Claim Workflow
1. **Submitted** → Lecturer submits claim
2. **UnderReview** → Coordinator reviews
3. **ApprovedByCoordinator** → Coordinator approves
4. **Approved** → Manager gives final approval
5. **Rejected** → Can be rejected at any review stage

## Notes for Assignment

- Code is written at a student-friendly level (2nd year)
- Clear naming conventions
- Helpful comments explaining important logic
- Simple patterns, not over-engineered
- Both client-side and server-side validation
- Clean, readable Razor views with Bootstrap styling



