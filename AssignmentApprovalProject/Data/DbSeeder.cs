using AssignmentApprovalProject.Models;
using Microsoft.AspNetCore.Identity;

namespace AssignmentApprovalProject.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesTeacherAdminAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            // ✅ Roles
            if (!await roleManager.RoleExistsAsync("Student"))
                await roleManager.CreateAsync(new IdentityRole("Student"));

            if (!await roleManager.RoleExistsAsync("Teacher"))
                await roleManager.CreateAsync(new IdentityRole("Teacher"));

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            if (!await roleManager.RoleExistsAsync("HOD"))
            { 
                await roleManager.CreateAsync(new IdentityRole("HOD"));
            }

            // ✅ Default Teacher
            var teacherEmail = "teacher@test.com";
            var teacherPassword = "Teacher@123";

            var teacherUser = await userManager.FindByEmailAsync(teacherEmail);
            if (teacherUser == null)
            {
                teacherUser = new ApplicationUser
                {
                    UserName = teacherEmail,
                    Email = teacherEmail,
                    EmailConfirmed = true,
                    IsActive = true,
                    IsDeleted = false
                };
                await userManager.CreateAsync(teacherUser, teacherPassword);
            }

            if (!await userManager.IsInRoleAsync(teacherUser, "Teacher"))
                await userManager.AddToRoleAsync(teacherUser, "Teacher");

            // ✅ Default Admin
            var adminEmail = "admin@test.com";
            var adminPassword = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    IsActive = true,
                    IsDeleted = false
                };
                await userManager.CreateAsync(adminUser, adminPassword);
            }

            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}