using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Microsoft.Data.SqlClient;
using LibraryManagementSystem.Models.Interfaces;
using Microsoft.Extensions.Configuration;

namespace LibraryManagementSystem.Models.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly string connectionString;

        public BookRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("LibraryDBConnection") 
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;";
        }

        public List<Book> GetAll()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var books = con.Query<Book>("SELECT * FROM Books").ToList();
            con.Close();
            return books;
        }

        public Book? GetById(int id)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var book = con.QueryFirstOrDefault<Book>("SELECT * FROM Books WHERE BookId = @Id", new { Id = id });
            con.Close();
            return book;
        }

        public void Add(Book book)
        {
            string query = @"
                INSERT INTO Books (Title, Author, Category, TotalCopies, AvailableCopies, AddedDate)
                VALUES (@Title, @Author, @Category, @TotalCopies, @AvailableCopies, @AddedDate)";
            
            using var con = new SqlConnection(connectionString);
            con.Open();
            con.Execute(query, book);
            con.Close();
        }

        public void Update(Book book)
        {
            string query = @"
                UPDATE Books SET
                    Title = @Title,
                    Author = @Author,
                    Category = @Category,
                    TotalCopies = @TotalCopies,
                    AvailableCopies = @AvailableCopies,
                    AddedDate = @AddedDate
                WHERE BookId = @BookId";
            
            using var con = new SqlConnection(connectionString);
            con.Open();
            con.Execute(query, book);
            con.Close();
        }

        public void Delete(int id)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();

            int activeIssues = con.ExecuteScalar<int>(
                "SELECT COUNT(1) FROM IssueRecords WHERE BookId = @Id AND Status = 'Issued'",
                new { Id = id }
            );

            if (activeIssues > 0)
            {
                con.Close();
                throw new InvalidOperationException("Cannot delete book. Some copies are still issued.");
            }

            con.Execute("DELETE FROM Books WHERE BookId = @Id", new { Id = id });
            con.Close();
        }

        public List<Book> GetAvailableBooks()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var books = con.Query<Book>("SELECT * FROM Books WHERE AvailableCopies > 0").ToList();
            con.Close();
            return books;
        }

        public List<Book> SearchBooks(string? title, string? author, string? category)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            
            string query = "SELECT * FROM Books WHERE 1=1";
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(title))
            {
                query += " AND Title LIKE '%' + @Title + '%'";
                parameters.Add("Title", title);
            }

            if (!string.IsNullOrWhiteSpace(author))
            {
                query += " AND Author LIKE '%' + @Author + '%'";
                parameters.Add("Author", author);
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                if (category == "Others")
                    query += " AND Category NOT IN ('Fiction','Science','Technology','History','Biography')";
                else
                {
                    query += " AND Category = @Category";
                    parameters.Add("Category", category);
                }
            }

            var books = con.Query<Book>(query, parameters).ToList();
            con.Close();
            return books;
        }
    }
}