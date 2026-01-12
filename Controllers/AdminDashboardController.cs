using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models.Interfaces;
using LibraryManagementSystem.ViewModels;
using System.Linq;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Policy = "Dashboard.Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly IBookRepository _bookRepo;
        private readonly IMemberRepository _memberRepo;
        private readonly IIssueRecordRepository _issueRepo;

        public AdminDashboardController(
            IBookRepository bookRepo,
            IMemberRepository memberRepo,
            IIssueRecordRepository issueRepo)
        {
            _bookRepo = bookRepo;
            _memberRepo = memberRepo;
            _issueRepo = issueRepo;
        }

        public IActionResult Index()
        {
            var books = _bookRepo.GetAll();
            var members = _memberRepo.GetAll();
            var issues = _issueRepo.GetAll();

            var model = new AdminDashboardViewModel
            {
                // Books
                TotalBooks = books.Count,
                AvailableBooks = books.Sum(b => b.AvailableCopies),
                IssuedBooks = issues.Count(i => i.Status == "Issued"),

                // Members
                TotalMembers = members.Count,
                ActiveMembers = members.Count(m => m.IsActive),
                InactiveMembers = members.Count(m => !m.IsActive),

                // Issue Records
                OverdueRecords = _issueRepo.GetOverdueRecords().Count,
                ReturnedRecords = _issueRepo.GetReturnedRecords().Count,

                // Recent data (latest 5)
                RecentBooks = books
                    .OrderByDescending(b => b.AddedDate)
                    .Take(5)
                    .ToList(),

                RecentMembers = members
                    .OrderByDescending(m => m.MembershipDate)
                    .Take(5)
                    .ToList(),

                RecentIssues = issues
                    .OrderByDescending(i => i.IssueDate)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }
    }
}
