using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using CourseHub.Lab24.Authorization.Requirements;
using CourseHub.Lab24.Models;
using Microsoft.AspNetCore.Authorization;

namespace CourseHub.Lab24.Authorization.Handlers
{
    public class CourseOwnershipHandler : AuthorizationHandler<CourseOwnershipRequirement, Course>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            CourseOwnershipRequirement requirement,
            Course resource)
        {
            // 1. Admin users bypass the ownership restriction
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // 2. Only Faculty members can be verified for course ownership
            if (!context.User.IsInRole("Faculty"))
            {
                return Task.CompletedTask;
            }

            // 3. Extract authenticated User ID from JWT claims
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (int.TryParse(userIdClaim, out var userId) && resource.FacultyId == userId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
