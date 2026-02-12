using Microsoft.AspNetCore.Identity;

namespace HRMS.Models
{
    public static class RoleSeeder
    {
        public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync("HRManager"))
            {
                await roleManager.CreateAsync(new IdentityRole("HRManager"));
            }

            if (!await roleManager.RoleExistsAsync("Employee"))
            {
                await roleManager.CreateAsync(new IdentityRole("Employee"));
            }
        }

        public static async Task SeedAdmin(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "admin@hrms.com";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "HR Admin",
                    Role = "HRManager",
                    Department = "HR",
                    JobTitle = "Manager",
                    Status = "Active"
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "HRManager");
                }
            }
        }

      }
}
