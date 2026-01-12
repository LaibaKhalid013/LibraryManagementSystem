using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.Interfaces;
using LibraryManagementSystem.Authorization.Requirements;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryManagementSystem.Areas.Identity.Data;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Controllers
{
    [Authorize]
    public class IssueRecordController : Controller
    {
        private readonly IIssueRecordRepository _issueRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IAuthorizationService _authorizationService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notificationService;

        public IssueRecordController(
            IIssueRecordRepository issueRepository,
            IBookRepository bookRepository,
            IMemberRepository memberRepository,
            IAuthorizationService authorizationService,
            UserManager<ApplicationUser> userManager,
            INotificationService notificationService)
        {
            _issueRepository = issueRepository;
            _bookRepository = bookRepository;
            _memberRepository = memberRepository;
            _authorizationService = authorizationService;
            _userManager = userManager;
            _notificationService = notificationService;
        }

        [Authorize]
        public IActionResult Index()
        {
            List<IssueRecord> records;
            var userId = _userManager.GetUserId(User);

            if (User.IsInRole("Member"))
            {
                var member = _memberRepository.GetByUserId(userId);
                records = member != null
                    ? _issueRepository.GetByMemberId(member.MemberId)
                    : new List<IssueRecord>();
            }
            else
            {
                records = _issueRepository.GetAll();
            }

            foreach (var record in records)
            {
                record.Book = _bookRepository.GetById(record.BookId);
                record.Member = _memberRepository.GetById(record.MemberId);
            }

            return View(records);
        }

        [Authorize(Roles = "Member")]
        public IActionResult MyRecords()
        {
            var userId = _userManager.GetUserId(User);
            var member = _memberRepository.GetByUserId(userId);
            if (member == null) return NotFound();

            var records = _issueRepository.GetByMemberId(member.MemberId);
            foreach (var record in records)
            {
                record.Book = _bookRepository.GetById(record.BookId);
                record.Member = member;
            }

            return View("Index", records);
        }

        [HttpGet]
        [Authorize(Policy = "Issue.Write")]
        public IActionResult Issue()
        {
            ViewBag.Books = _bookRepository.GetAvailableBooks() ?? new List<Book>();
            ViewBag.Members = _memberRepository.GetActiveMembers() ?? new List<Member>();

            // Read cookie for last selected member
            int? lastMemberId = null;
            if (Request.Cookies.ContainsKey("LastSelectedMemberId"))
            {
                lastMemberId = Convert.ToInt32(Request.Cookies["LastSelectedMemberId"]);
            }
            ViewBag.LastSelectedMemberId = lastMemberId;

            return View(new IssueRecord());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Issue.Write")]
        public async Task<IActionResult> Issue(IssueRecord record)
        {
            if (record.BookId == 0 || record.MemberId == 0)
            {
                TempData["ErrorMessage"] = "Please select a valid Book and Member.";
                return RedirectToAction("Issue");
            }

            var book = _bookRepository.GetById(record.BookId);
            if (book == null || book.AvailableCopies <= 0)
            {
                TempData["ErrorMessage"] = "No available copies for this book.";
                return RedirectToAction("Issue");
            }

            // Update available copies
            book.AvailableCopies -= 1;
            _bookRepository.Update(book);

            // Set issue record details
            record.IssueDate = DateTime.Now;
            record.DueDate = DateTime.Now.AddDays(14);
            record.Status = "Issued";

            _issueRepository.Add(record);

            // Store last selected member in cookie (expires in 3 days)
            Response.Cookies.Append(
                "LastSelectedMemberId",
                record.MemberId.ToString(),
                new Microsoft.AspNetCore.Http.CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddDays(3)
                });

            TempData["SuccessMessage"] = "Book issued successfully!";
            await _notificationService.NotifyBookIssued(book.Title);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Policy = "Issue.Return")]
        public async Task<IActionResult> Return(int id)
        {
            var record = _issueRepository.GetById(id);
            if (record == null) return NotFound();

            record.Book = _bookRepository.GetById(record.BookId);
            record.Member = _memberRepository.GetById(record.MemberId);

            var authResult = await _authorizationService.AuthorizeAsync(User, record, new IssueRecordOwnerRequirement());
            if (!authResult.Succeeded && !User.HasClaim("Permission", "Issue.Return"))
                return Forbid();

            return View(record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Issue.Return")]
        public async Task<IActionResult> ReturnConfirmed(int issueId)
        {
            var record = _issueRepository.GetById(issueId);
            if (record == null) return NotFound();

            var authResult = await _authorizationService.AuthorizeAsync(User, record, new IssueRecordOwnerRequirement());
            if (!authResult.Succeeded && !User.HasClaim("Permission", "Issue.Return"))
                return Forbid();

            var book = _bookRepository.GetById(record.BookId);
            if (book != null)
            {
                book.AvailableCopies += 1;
                _bookRepository.Update(book);
            }

            record.ReturnDate = DateTime.Now;
            record.Status = "Returned";
            _issueRepository.Update(record);

            TempData["SuccessMessage"] = "Book returned successfully!";
            await _notificationService.NotifyBookReturned(book?.Title ?? "Book");

            return RedirectToAction("Index");
        }

        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var record = _issueRepository.GetById(id);
            if (record == null) return NotFound();

            record.Book = _bookRepository.GetById(record.BookId);
            record.Member = _memberRepository.GetById(record.MemberId);

            var authResult = await _authorizationService.AuthorizeAsync(User, record, new IssueRecordOwnerRequirement());
            if (!authResult.Succeeded && !User.HasClaim("Permission", "Issue.Read"))
                return Forbid();

            return View(record);
        }

        [Authorize(Policy = "Issue.Delete")]
        public IActionResult Delete(int id)
        {
            var record = _issueRepository.GetById(id);
            if (record == null) return NotFound();

            record.Book = _bookRepository.GetById(record.BookId);
            record.Member = _memberRepository.GetById(record.MemberId);

            return View(record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Issue.Delete")]
        public IActionResult DeleteConfirmed(int issueId)
        {
            _issueRepository.Delete(issueId);
            TempData["SuccessMessage"] = "Issue record deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
