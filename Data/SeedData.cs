using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using System.Linq;
using System.Threading.Tasks;
using System;
using LibraryManagementSystem.Areas.Identity.Data;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var dbContext = services.GetRequiredService<ApplicationDbContext>();

            string[] roles = { "Admin", "Librarian", "Member" };
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            var admin = await CreateUserIfNotExists(userManager, "admin@library.com", "Admin123!", "Admin");
            await AddPermissions(userManager, admin, new[]
            {
                "Book.Read","Book.Write","Book.Delete",
                "Member.Read","Member.Write","Member.Delete",
                "Issue.Read","Issue.Write","Issue.Return","Issue.Delete",
                "Dashboard.Admin"
            });

            var librarian = await CreateUserIfNotExists(userManager, "librarian@library.com", "Librarian123!", "Librarian");
            await AddPermissions(userManager, librarian, new[]
            {
                "Book.Read","Book.Write",
                "Member.Read",
                "Issue.Read","Issue.Write","Issue.Return",
                "Dashboard.View"
            });

            var member = await CreateUserIfNotExists(userManager, "member@library.com", "Member123!", "Member");
            await CreateMemberIfNotExists(dbContext, userManager, member, "Member User", "member@library.com", "5551234567", "123 Member Street");
            await AddPermissions(userManager, member, new[]
            {
                "Book.Read",        // Members can read books
                "Member.Profile",   // Members can view their profile
                "Issue.Read"        // Members can view their issue records
            });
        }

        private static async Task<ApplicationUser> CreateUserIfNotExists(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser { 
                    UserName = email, 
                    Email = email, 
                    EmailConfirmed = true 
                };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    throw new Exception($"Failed to create user {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            if (!await userManager.IsInRoleAsync(user, role))
                await userManager.AddToRoleAsync(user, role);

            return user;
        }

        private static async Task CreateMemberIfNotExists(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ApplicationUser user,
            string fullName,
            string email,
            string phone,
            string address)
        {
            if (await userManager.IsInRoleAsync(user, "Member"))
            {
                var existingMember = await context.Members
                    .FirstOrDefaultAsync(m => m.UserId == user.Id);
                
                if (existingMember == null)
                {
                    var member = new Member
                    {
                        UserId = user.Id,
                        FullName = fullName,
                        Email = email,
                        Phone = phone,
                        Address = address,
                        IsActive = true,
                        MembershipDate = DateTime.Now
                    };
                    context.Members.Add(member);
                    await context.SaveChangesAsync();
                }
            }
        }

        private static async Task AddPermissions(UserManager<ApplicationUser> userManager, ApplicationUser user, string[] permissions)
        {
            var existingClaims = await userManager.GetClaimsAsync(user);
            
            var permissionClaims = existingClaims.Where(c => c.Type == "Permission").ToList();
            foreach (var claim in permissionClaims)
            {
                await userManager.RemoveClaimAsync(user, claim);
            }
            
            foreach (var permission in permissions)
            {
                await userManager.AddClaimAsync(user, new Claim("Permission", permission));
            }
        }
    }
}