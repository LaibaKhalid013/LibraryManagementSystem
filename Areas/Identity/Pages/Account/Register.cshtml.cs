using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using LibraryManagementSystem.Areas.Identity.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace LibraryManagementSystem.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly IUserEmailStore<ApplicationUser> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly ApplicationDbContext _context;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public string ReturnUrl { get; set; } = string.Empty;

        public class InputModel
        {
            [Required]
            [Display(Name = "Full Name")]
            public string FullName { get; set; } = string.Empty;

            [Required]
            [Phone]
            [Display(Name = "Phone Number")]
            public string Phone { get; set; } = string.Empty;

            [Required]
            public string Address { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // ================= CREATE APPLICATION USER =================
            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                EmailConfirmed = true
            };

            await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
            await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);

            var result = await _userManager.CreateAsync(user, Input.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }

            _logger.LogInformation("User created a new account with password.");

            // ================= ADD TO MEMBER ROLE =================
            await _userManager.AddToRoleAsync(user, "Member");

            // ================= ADD ALL NECESSARY CLAIMS =================
            // Member needs these 3 claims to access everything
            await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim("Permission", "Member.Profile"));
            await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim("Permission", "Book.Read"));
            await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim("Permission", "Issue.Read"));

            // ================= CREATE MEMBER PROFILE =================
            var member = new Member
            {
                UserId = user.Id,
                FullName = Input.FullName,
                Email = Input.Email,
                Phone = Input.Phone,
                Address = Input.Address,
                IsActive = true,
                MembershipDate = DateTime.Now
            };

            try
            {
                _context.Members.Add(member);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Member profile created for user: {Email}", Input.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating member profile for user: {Email}", Input.Email);
                // If member creation fails, delete the user
                await _userManager.DeleteAsync(user);
                ModelState.AddModelError(string.Empty, "Error creating member profile. Please try again.");
                return Page();
            }

            // ================= SIGN IN =================
            await _signInManager.SignInAsync(user, isPersistent: false);

            // ================= REDIRECT TO PROFILE =================
            return LocalRedirect(returnUrl);
        }

        private IUserEmailStore<ApplicationUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<ApplicationUser>)_userStore;
        }
    }
}