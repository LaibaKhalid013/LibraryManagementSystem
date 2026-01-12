// using Xunit;
// using Moq;
// using Microsoft.AspNetCore.Mvc;
// using LibraryManagementSystem.Controllers;
// using LibraryManagementSystem.Models;
// using LibraryManagementSystem.Models.Interfaces;
// using LibraryManagementSystem.Services;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using System;

// public class BookControllerTests
// {
//     private readonly Mock<IBookRepository> _mockRepo;
//     private readonly Mock<INotificationService> _mockNotify;
//     private readonly BookController _controller;

//     public BookControllerTests()
//     {
//         _mockRepo = new Mock<IBookRepository>();
//         _mockNotify = new Mock<INotificationService>();

//         _controller = new BookController(
//             _mockRepo.Object,
//             _mockNotify.Object
//         );
//     }

//     [Fact]
//     public void Index_ReturnsView_WithBooks()
//     {
//         _mockRepo.Setup(r => r.GetAll())
//             .Returns(new List<Book> { new Book { Title = "Test Book" } });

//         var result = _controller.Index();

//         var view = Assert.IsType<ViewResult>(result);
//         var model = Assert.IsAssignableFrom<List<Book>>(view.Model);
//         Assert.Single(model);
//     }

//     [Fact]
//     public void Details_InvalidId_ReturnsNotFound()
//     {
//         _mockRepo.Setup(r => r.GetById(1)).Returns((Book)null);

//         var result = _controller.Details(1);

//         Assert.IsType<NotFoundResult>(result);
//     }

//     [Fact]
//     public async Task Add_InvalidTotalCopies_ReturnsView()
//     {
//         var book = new Book { TotalCopies = 0 };

//         var result = await _controller.Add(book);

//         Assert.False(_controller.ModelState.IsValid);
//         Assert.IsType<ViewResult>(result);
//     }

//     [Fact]
//     public async Task Add_ValidBook_RedirectsAndNotifies()
//     {
//         var book = new Book
//         {
//             Title = "Clean Code",
//             Author = "Robert Martin",
//             TotalCopies = 5
//         };

//         var result = await _controller.Add(book);

//         _mockRepo.Verify(r => r.Add(It.IsAny<Book>()), Times.Once);
//         _mockNotify.Verify(n => n.NotifyBookAdded(book.Title, book.Author), Times.Once);

//         var redirect = Assert.IsType<RedirectToActionResult>(result);
//         Assert.Equal("Index", redirect.ActionName);
//     }

//     [Fact]
//     public async Task Edit_InvalidAvailableCopies_ReturnsView()
//     {
//         var book = new Book
//         {
//             BookId = 1,
//             TotalCopies = 5,
//             AvailableCopies = 10
//         };

//         var result = await _controller.Edit(1, book);

//         Assert.False(_controller.ModelState.IsValid);
//         Assert.IsType<ViewResult>(result);
//     }

//     [Fact]
//     public async Task DeleteConfirmed_ActiveIssue_ShowsError()
//     {
//         var book = new Book { BookId = 1, Title = "Test Book" };

//         _mockRepo.Setup(r => r.GetById(1)).Returns(book);
//         _mockRepo.Setup(r => r.Delete(1))
//             .Throws(new InvalidOperationException("Cannot delete book"));

//         var result = await _controller.DeleteConfirmed(1);

//         var redirect = Assert.IsType<RedirectToActionResult>(result);
//         Assert.Equal("Index", redirect.ActionName);
//     }
// }
