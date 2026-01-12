using Microsoft.AspNetCore.Authorization;
using LibraryManagementSystem.Authorization.Requirements;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Areas.Identity.Data;

namespace LibraryManagementSystem.Authorization.Handlers
{
    public class MemberOwnerAuthorizationHandler
        : AuthorizationHandler<MemberOwnerRequirement, Member>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public MemberOwnerAuthorizationHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            MemberOwnerRequirement requirement,
            Member resource)
        {
            if (context.User.Identity == null || resource == null)
                return Task.CompletedTask;

            var userId = _userManager.GetUserId(context.User);

            // Allow member owner or admin
            if (resource.UserId == userId || context.User.IsInRole("Admin"))
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}
