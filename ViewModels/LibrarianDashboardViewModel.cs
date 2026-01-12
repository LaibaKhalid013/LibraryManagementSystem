using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.ViewModels
{
    public class LibrarianDashboardViewModel
    {
        // Books
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int IssuedBooks { get; set; }

        // Members
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }

        // Issue Records
        public int OverdueRecords { get; set; }

        // Optional: lists for tables
        public List<Book> RecentBooks { get; set; }
        public List<Member> RecentMembers { get; set; }
        public List<IssueRecord> CurrentIssues { get; set; }
    }
}
