using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Microsoft.Data.SqlClient;
using LibraryManagementSystem.Models.Interfaces;
using Microsoft.Extensions.Configuration;

namespace LibraryManagementSystem.Models.Repositories
{
    public class IssueRecordRepository : IIssueRecordRepository
    {
        private readonly string connectionString;

        public IssueRecordRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("LibraryDBConnection") 
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;";
        }

        public List<IssueRecord> GetAll()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var result = con.Query<IssueRecord>("SELECT * FROM IssueRecords").ToList();
            con.Close();
            return result;
        }

        public IssueRecord? GetById(int id)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var result = con.QueryFirstOrDefault<IssueRecord>("SELECT * FROM IssueRecords WHERE IssueId = @Id", new { Id = id });
            con.Close();
            return result;
        }

        public void Add(IssueRecord issueRecord)
        {
            string query = @"
                INSERT INTO IssueRecords
                (BookId, MemberId, IssueDate, DueDate, ReturnDate, Status)
                VALUES
                (@BookId, @MemberId, @IssueDate, @DueDate, @ReturnDate, @Status)";

            using var con = new SqlConnection(connectionString);
            con.Open();
            con.Execute(query, issueRecord);
            con.Close();
        }

        public void Update(IssueRecord issueRecord)
        {
            string query = @"
                UPDATE IssueRecords SET
                    BookId = @BookId,
                    MemberId = @MemberId,
                    IssueDate = @IssueDate,
                    DueDate = @DueDate,
                    ReturnDate = @ReturnDate,
                    Status = @Status
                WHERE IssueId = @IssueId";

            using var con = new SqlConnection(connectionString);
            con.Open();
            con.Execute(query, issueRecord);
            con.Close();
        }

        public void Delete(int id)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            con.Execute("DELETE FROM IssueRecords WHERE IssueId = @Id", new { Id = id });
            con.Close();
        }

        public List<IssueRecord> GetOverdueRecords()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var result = con.Query<IssueRecord>(
                "SELECT * FROM IssueRecords WHERE Status = 'Issued' AND DueDate < GETDATE()").ToList();
            con.Close();
            return result;
        }

        public List<IssueRecord> GetReturnedRecords()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var result = con.Query<IssueRecord>(
                "SELECT * FROM IssueRecords WHERE Status = 'Returned'").ToList();
            con.Close();
            return result;
        }

        public List<IssueRecord> GetByMemberId(int memberId)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var result = con.Query<IssueRecord>(
                "SELECT * FROM IssueRecords WHERE MemberId = @MemberId",
                new { MemberId = memberId }).ToList();
            con.Close();
            return result;
        }

        public List<IssueRecord> GetByBookId(int bookId)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var result = con.Query<IssueRecord>(
                "SELECT * FROM IssueRecords WHERE BookId = @BookId",
                new { BookId = bookId }).ToList();
            con.Close();
            return result;
        }

        public List<IssueRecord> GetCurrentlyIssued()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var result = con.Query<IssueRecord>(
                "SELECT * FROM IssueRecords WHERE Status = 'Issued'").ToList();
            con.Close();
            return result;
        }
    }
}