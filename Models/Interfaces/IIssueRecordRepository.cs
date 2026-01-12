using System.Collections.Generic;

namespace LibraryManagementSystem.Models.Interfaces
{
    public interface IIssueRecordRepository
    {
        List<IssueRecord> GetAll();
        IssueRecord GetById(int id);
        void Add(IssueRecord issueRecord);
        void Update(IssueRecord issueRecord);
        void Delete(int id);
        List<IssueRecord> GetOverdueRecords(); 
        List<IssueRecord> GetReturnedRecords();
        List<IssueRecord> GetByMemberId(int memberId);
        List<IssueRecord> GetByBookId(int bookId);
        List<IssueRecord> GetCurrentlyIssued(); 
    }
}
