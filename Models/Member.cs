using System;
using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.Areas.Identity.Data;

namespace LibraryManagementSystem.Models
{
    public class Member
    {
        public int MemberId { get; set; }
        
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        
        [Required(ErrorMessage = "Full Name is required")]
        [MinLength(3, ErrorMessage = "Full Name must be at least 3 characters")]
        [MaxLength(200, ErrorMessage = "Full Name cannot exceed 200 characters")]
        public string FullName { get; set; } = "";
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
        public string Email { get; set; } = "";
        
        [MaxLength(50, ErrorMessage = "Phone cannot exceed 50 characters")]
        public string? Phone { get; set; }
        
        [MaxLength(300, ErrorMessage = "Address cannot exceed 300 characters")]
        public string? Address { get; set; }
        
        [Required(ErrorMessage = "Membership Date is required")]
        [DataType(DataType.Date)]
        public DateTime MembershipDate { get; set; } = DateTime.Now;
        
        public bool IsActive { get; set; } = true;
        
        public override string ToString()
        {
            return $"{FullName} ({Email})";
        }
    }
}