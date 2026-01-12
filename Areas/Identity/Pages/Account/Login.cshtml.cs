using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using LibraryManagementSystem.Areas.Identity.Data;
using LibraryManagementSystem.Models.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly IServiceProvider _serviceProvider;

        public LoginModel(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            ILogger<LoginModel> logger,
            IServiceProvider serviceProvider)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();
        public string? ReturnUrl { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string? returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage!);
            }

            ReturnUrl = returnUrl ?? Url.Content("~/");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!ModelState.IsValid)
                return Page();

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            _logger.LogInformation("User logged in.");

            // Check user's ROLE first
            var roles = await _userManager.GetRolesAsync(user);
            
            if (roles.Contains("Admin"))
            {
                return RedirectToAction("Index", "AdminDashboard");
            }
            else if (roles.Contains("Librarian"))
            {
                return RedirectToAction("Index", "LibrarianDashboard");
            }
            else if (roles.Contains("Member"))
            {
                // CRITICAL FIX: Use MemberRepository instead of ApplicationDbContext
                using (var scope = _serviceProvider.CreateScope())
                {
                    var memberRepository = scope.ServiceProvider.GetRequiredService<IMemberRepository>();
                    
                    // Check if member exists by email OR userId
                    var existingMember = memberRepository.GetAll()
                        .FirstOrDefault(m => m.Email == user.Email || m.UserId == user.Id);
                    
                    if (existingMember == null)
                    {
                        // Create member profile in LibraryDB
                        var newMember = new Member
                        {
                            UserId = user.Id,
                            FullName = user.UserName ?? user.Email?.Split('@')[0] ?? "Member",
                            Email = user.Email ?? "",
                            Phone = "Not set",
                            Address = "Not set",
                            IsActive = true,
                            MembershipDate = DateTime.Now
                        };
                        
                        memberRepository.Add(newMember);
                        _logger.LogInformation($"Created member profile for {user.Email}");
                    }
                    else if (string.IsNullOrEmpty(existingMember.UserId))
                    {
                        // Update existing member with UserId
                        existingMember.UserId = user.Id;
                        memberRepository.Update(existingMember);
                        _logger.LogInformation($"Linked existing member {existingMember.Email} to user {user.Id}");
                    }
                }
                
                return RedirectToAction("MyProfile", "Member");
            }

            return LocalRedirect(returnUrl!);
        }
    }
}