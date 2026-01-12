using Microsoft.AspNetCore.Authorization;

namespace LibraryManagementSystem.Authorization.Requirements
{
    public class IssueRecordOwnerRequirement : IAuthorizationRequirement
    {
        public IssueRecordOwnerRequirement()
        {

        }
    }
}
