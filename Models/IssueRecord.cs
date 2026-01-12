using System;

namespace LibraryManagementSystem.Models
{
    public class IssueRecord
    {
        public int IssueId { get; set; } 
        public int BookId { get; set; }
        public int MemberId { get; set; }

        public DateTime IssueDate { get; set; } 
        public DateTime DueDate { get; set; } 
        public DateTime? ReturnDate { get; set; } 
        public string Status { get; set; } = "Issued"; 

        public Book Book { get; set; } = new Book();
        public Member Member { get; set; } = new Member();
    }
}
