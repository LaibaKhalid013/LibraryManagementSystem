using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models.Interfaces;
using LibraryManagementSystem.ViewModels;
using System.Linq;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Policy = "Dashboard.View")]
    public class LibrarianDashboardController : Controller
    {
        private readonly IBookRepository _bookRepo;
        private readonly IMemberRepository _memberRepo;
        private readonly IIssueRecordRepository _issueRepo;

        public LibrarianDashboardController(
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
            var issued = _issueRepo.GetCurrentlyIssued();

            var model = new LibrarianDashboardViewModel
            {
                // Books
                TotalBooks = books.Count,
                AvailableBooks = books.Sum(b => b.AvailableCopies),
                IssuedBooks = issued.Count,

                // Members
                TotalMembers = members.Count,
                ActiveMembers = members.Count(m => m.IsActive),

                // Issue Records
                OverdueRecords = _issueRepo.GetOverdueRecords().Count,

                // Recent activity
                RecentBooks = books
                    .OrderByDescending(b => b.AddedDate)
                    .Take(5)
                    .ToList(),

                RecentMembers = members
                    .OrderByDescending(m => m.MembershipDate)
                    .Take(5)
                    .ToList(),

                CurrentIssues = issued
                    .OrderByDescending(i => i.IssueDate)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }
    }
}
