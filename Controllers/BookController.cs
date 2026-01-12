using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.Interfaces;
using LibraryManagementSystem.Services;
using System;

namespace LibraryManagementSystem.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookRepository _bookRepository;
        private readonly INotificationService _notificationService;

        public BookController(IBookRepository bookRepository, INotificationService notificationService)
        {
            _bookRepository = bookRepository;
            _notificationService = notificationService;
        }

        [Authorize(Policy = "Book.Read")]
        public IActionResult Index()
        {
            var books = _bookRepository.GetAll();
            return View(books);
        }

        [Authorize(Policy = "Book.Read")]
        public IActionResult Details(int id)
        {
            var book = _bookRepository.GetById(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [Authorize(Policy = "Book.Write")]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Policy = "Book.Write")]
        public async Task<IActionResult> Add(Book book)
        {
            book.AvailableCopies = book.TotalCopies;
            
            if (book.TotalCopies <= 0)
            {
                ModelState.AddModelError("TotalCopies", "Total copies must be greater than 0");
            }
            
            if (book.AvailableCopies > book.TotalCopies)
            {
                ModelState.AddModelError("AvailableCopies", "Available copies cannot exceed total copies");
            }

            if (ModelState.IsValid)
            {
                _bookRepository.Add(book);
                TempData["SuccessMessage"] = "Book added successfully!";
                await _notificationService.NotifyBookAdded(book.Title, book.Author);
                return RedirectToAction("Index");
            }

            return View(book);
        }

        [Authorize(Policy = "Book.Write")]
        public IActionResult Edit(int id)
        {
            var book = _bookRepository.GetById(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost]
        [Authorize(Policy = "Book.Write")]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.BookId) return NotFound();
            
            if (book.TotalCopies <= 0)
            {
                ModelState.AddModelError("TotalCopies", "Total copies must be greater than 0");
            }
            
            if (book.AvailableCopies > book.TotalCopies)
            {
                ModelState.AddModelError("AvailableCopies", "Available copies cannot exceed total copies");
            }
            
            if (book.AvailableCopies < 0)
            {
                ModelState.AddModelError("AvailableCopies", "Available copies cannot be negative");
            }

            if (ModelState.IsValid)
            {
                _bookRepository.Update(book);
                TempData["SuccessMessage"] = "Book updated successfully!";
                await _notificationService.NotifyBookUpdated(book.Title);
                return RedirectToAction("Index");
            }

            return View(book);
        }

        [Authorize(Policy = "Book.Delete")]
        public IActionResult Delete(int id)
        {
            var book = _bookRepository.GetById(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Policy = "Book.Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = _bookRepository.GetById(id);
            if (book == null) return NotFound();
            try
            {
                _bookRepository.Delete(id);
                TempData["SuccessMessage"] = "Book deleted successfully!";
                await _notificationService.NotifyBookDeleted(book.Title);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                TempData["ErrorMessage"] = "Cannot delete this book because it has related issue records. History must be preserved.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        [Authorize(Policy = "Book.Read")]
        public IActionResult Available()
        {
            var books = _bookRepository.GetAvailableBooks();
            return View(books);
        }

        [Authorize(Policy = "Book.Read")]
        public IActionResult Search(string title, string author, string category)
        {
            var books = _bookRepository.SearchBooks(
                string.IsNullOrWhiteSpace(title) ? null : title,
                string.IsNullOrWhiteSpace(author) ? null : author,
                string.IsNullOrWhiteSpace(category) ? null : category
            );

            return PartialView("_BookTable", books);
        }
    }
}