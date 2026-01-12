using Microsoft.AspNetCore.Authorization;
using LibraryManagementSystem.Authorization.Requirements;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Authorization.Handlers
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            if (!context.User.Identity?.IsAuthenticated ?? true)
                return Task.CompletedTask;

            var hasPermission = context.User.Claims.Any(c =>
                c.Type == "Permission" &&
                c.Value == requirement.Permission
            );

            if (hasPermission)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
