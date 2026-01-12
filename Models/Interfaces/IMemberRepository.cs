using System.Collections.Generic;

namespace LibraryManagementSystem.Models.Interfaces
{
    public interface IMemberRepository
    {
        List<Member> GetAll();
        Member GetById(int id);
        void Add(Member member);
        void Update(Member member);
        void Delete(int id);
        List<Member> GetActiveMembers();
        List<Member> GetInactiveMembers();
        Member GetByEmail(string email);
        List<Member> SearchByName(string name);
        bool HasIssueRecords(int memberId);
        Member GetByUserId(string userId);
        void ToggleStatus(int id);
    }
}
