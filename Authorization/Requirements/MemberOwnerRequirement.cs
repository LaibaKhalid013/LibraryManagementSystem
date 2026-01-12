using Microsoft.AspNetCore.Authorization;
namespace LibraryManagementSystem.Authorization.Requirements
{
    public class MemberOwnerRequirement : IAuthorizationRequirement
{
   public MemberOwnerRequirement()
   {}
}
}