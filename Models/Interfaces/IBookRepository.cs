using System.Collections.Generic;

namespace LibraryManagementSystem.Models.Interfaces
{
    public interface IBookRepository
    {
        List<Book> GetAll();
        Book GetById(int id);
        void Add(Book book);
        void Update(Book book);
        void Delete(int id);
        List<Book> GetAvailableBooks(); 
        List<Book> SearchBooks(string title, string author, string category);
    }
}
