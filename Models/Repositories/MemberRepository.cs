using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Microsoft.Data.SqlClient;
using LibraryManagementSystem.Models.Interfaces;
using Microsoft.Extensions.Configuration;

namespace LibraryManagementSystem.Models.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly string _connectionString;

        public MemberRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("LibraryDBConnection") 
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;";
        }

        public List<Member> GetAll()
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                string query = "SELECT * FROM Members ORDER BY FullName";
                con.Open();
                var members = con.Query<Member>(query).ToList();
                con.Close();
                return members;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAll: {ex.Message}");
                return new List<Member>();
            }
        }

        public Member GetById(int id)
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                string query = "SELECT * FROM Members WHERE MemberId = @Id";
                con.Open();
                var member = con.QueryFirstOrDefault<Member>(query, new { Id = id });
                con.Close();
                return member;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetById: {ex.Message}");
                return null;
            }
        }

        public void Add(Member member)
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                
                string query = @"INSERT INTO Members (UserId, FullName, Email, Phone, Address, MembershipDate, IsActive) 
                                VALUES (@UserId, @FullName, @Email, @Phone, @Address, @MembershipDate, @IsActive);
                                SELECT CAST(SCOPE_IDENTITY() as int)";
                
                con.Open();
                
                var memberId = con.ExecuteScalar<int>(query, new
                {
                    member.UserId,
                    member.FullName,
                    member.Email,
                    member.Phone,
                    member.Address,
                    MembershipDate = member.MembershipDate.Date,
                    member.IsActive
                });
                
                member.MemberId = memberId;
                
                con.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Add: {ex.Message}");
                throw;
            }
        }

        public void Update(Member member)
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                string query = @"UPDATE Members SET 
                                    UserId = @UserId,
                                    FullName = @FullName,
                                    Email = @Email,
                                    Phone = @Phone,
                                    Address = @Address,
                                    MembershipDate = @MembershipDate,
                                    IsActive = @IsActive
                                WHERE MemberId = @MemberId";
                
                con.Open();
                con.Execute(query, new
                {
                    member.UserId,
                    member.FullName,
                    member.Email,
                    member.Phone,
                    member.Address,
                    MembershipDate = member.MembershipDate.Date,
                    member.IsActive,
                    member.MemberId
                });
                con.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Update: {ex.Message}");
                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                con.Open();

                // FIXED: Check for ANY issue records (not just 'Issued')
                string issueQuery = "SELECT COUNT(1) FROM IssueRecords WHERE MemberId = @Id";
                
                int issueCount = con.ExecuteScalar<int>(issueQuery, new { Id = id });
                
                if (issueCount > 0)
                {
                    con.Close();
                    throw new InvalidOperationException(
                        $"Cannot delete member. Member has {issueCount} issue record(s) in the system. " +
                        "You must delete their borrowing history first from the Issue Records page.");
                }

                string query = "DELETE FROM Members WHERE MemberId = @Id";
                con.Execute(query, new { Id = id });
                con.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Delete: {ex.Message}");
                throw;
            }
        }

        public List<Member> GetActiveMembers()
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                string query = "SELECT * FROM Members WHERE IsActive = 1 ORDER BY FullName";
                con.Open();
                var members = con.Query<Member>(query).ToList();
                con.Close();
                return members;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetActiveMembers: {ex.Message}");
                return new List<Member>();
            }
        }

        public List<Member> GetInactiveMembers()
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                string query = "SELECT * FROM Members WHERE IsActive = 0 ORDER BY FullName";
                con.Open();
                var members = con.Query<Member>(query).ToList();
                con.Close();
                return members;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetInactiveMembers: {ex.Message}");
                return new List<Member>();
            }
        }

        public Member GetByEmail(string email)
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                string query = "SELECT * FROM Members WHERE Email = @Email";
                con.Open();
                var member = con.QueryFirstOrDefault<Member>(query, new { Email = email });
                con.Close();
                return member;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByEmail: {ex.Message}");
                return null;
            }
        }

        public List<Member> SearchByName(string name)
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                string query = "SELECT * FROM Members WHERE FullName LIKE '%' + @Name + '%' ORDER BY FullName";
                con.Open();
                var members = con.Query<Member>(query, new { Name = name }).ToList();
                con.Close();
                return members;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SearchByName: {ex.Message}");
                return new List<Member>();
            }
        }

        public bool HasIssueRecords(int memberId)
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                string query = "SELECT COUNT(1) FROM IssueRecords WHERE MemberId = @Id";
                con.Open();
                var hasRecords = con.ExecuteScalar<int>(query, new { Id = memberId }) > 0;
                con.Close();
                return hasRecords;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in HasIssueRecords: {ex.Message}");
                return false;
            }
        }

        public void ToggleStatus(int id)
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                string query = @"UPDATE Members 
                                SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
                                WHERE MemberId = @Id";
                con.Open();
                con.Execute(query, new { Id = id });
                con.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ToggleStatus: {ex.Message}");
                throw;
            }
        }

        public Member GetByUserId(string userId)
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                
                // SIMPLIFIED: Just check by UserId
                string query = "SELECT * FROM Members WHERE UserId = @UserId";
                
                con.Open();
                var member = con.QueryFirstOrDefault<Member>(query, new { UserId = userId });
                con.Close();
                
                return member;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByUserId: {ex.Message}");
                return null;
            }
        }
    }
}