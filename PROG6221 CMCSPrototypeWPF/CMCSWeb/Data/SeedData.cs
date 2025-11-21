using CMCSWeb.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CMCSWeb.Data
{
    // Class to seed initial data: roles and demo users
    public static class SeedData
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Define roles
            string[] roles = { "Lecturer", "ProgrammeCoordinator", "AcademicManager", "HR" };

            // Create roles if they don't exist
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create demo users if they don't exist
            await CreateUserIfNotExists(userManager, 
                email: "lecturer@cmcs.com",
                password: "Lecturer123!",
                fullName: "Dr. Jane Smith",
                role: "Lecturer");

            await CreateUserIfNotExists(userManager,
                email: "coordinator@cmcs.com",
                password: "Coord123!",
                fullName: "Prof. John Coordinator",
                role: "ProgrammeCoordinator");

            await CreateUserIfNotExists(userManager,
                email: "manager@cmcs.com",
                password: "Manager123!",
                fullName: "Dr. Sarah Manager",
                role: "AcademicManager");

            await CreateUserIfNotExists(userManager,
                email: "hr@cmcs.com",
                password: "HR123!",
                fullName: "Ms. Lisa HR",
                role: "HR");
        }

        private static async Task CreateUserIfNotExists(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string fullName,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }
    }
}



