using Microsoft.AspNetCore.Identity;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Areas.Identity.Data
{
    public class ApplicationUser : IdentityUser

    {
        public Member Member { get; set; }
    }
}
