using GymManagement.DAL.DATA.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.DATA.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager,
                                                   UserManager<ApplicationUser> userManager,
                                                   ILogger logger,
                                                   CancellationToken ct = default)
        {
            try
            {

                bool hasUsers = await userManager.Users.AnyAsync(ct);
                bool hasRoles = await roleManager.Roles.AnyAsync(ct);

                if (hasUsers && hasRoles) return;
                if (!hasRoles)
                {
                    var roles = new List<IdentityRole>()
                {
                    new IdentityRole("SuperAdmin"),
                    new IdentityRole("Admin"),
                };

                    foreach (var role in roles)
                    {
                        if (await roleManager.RoleExistsAsync(role.Name))
                        {
                            var roleResult = await roleManager.CreateAsync(role);
                            if (!roleResult.Succeeded)
                            {
                                logger.LogError($"Failed To Create Role : {role.Name} --- {string.Join(';', roleResult.Errors.Select(e => e.Description))}");
                            }
                        }
                    }
                }

                if (!hasUsers)
                {
                    var mainAdmin = new ApplicationUser()
                    {
                        FirstName = "Nada",
                        LastName = "Soliman",
                        Email = "nada@gmail.com",
                        UserName = "nadasoliman",
                        PhoneNumber = "01135512181"

                    };
                    await userManager.CreateAsync(mainAdmin, "P@ssw0rd");
                    await userManager.AddToRoleAsync(mainAdmin, "SuperAdmin");


                    var admin = new ApplicationUser()
                    {
                        FirstName = "Omar",
                        LastName = "Soliman",
                        Email = "omar2@gmail.com",
                        UserName = "omarsoliman",
                        PhoneNumber = "01235512181"
                    };

                    await userManager.CreateAsync(admin, "P@ssw9rd");
                    await userManager.AddToRoleAsync(admin, "Admin");


                    logger.LogInformation($"Identity Data Seeded");

                }

                return;

            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Identity Data Seeding Failed");
                throw;
            }
        }
    }
}
