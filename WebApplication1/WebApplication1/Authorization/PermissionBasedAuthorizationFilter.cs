using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Entity;

namespace WebApplication1.Authorization
{
    public class PermissionBasedAuthorizationFilter(AppDbContext dbContext) : IAsyncAuthorizationFilter
    {
        public  Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var attribute = context.ActionDescriptor.EndpointMetadata 
                .FirstOrDefault(x => x is CheckPermissionAttribute) as CheckPermissionAttribute;

            if (attribute is not null)
            {
                var claimIdentity=context.HttpContext.User.Identity as ClaimsIdentity;
                if (claimIdentity is null || !claimIdentity.IsAuthenticated)
                {
                    context.Result = new ForbidResult();
                }

                else
                {
                    var userId = int.Parse(claimIdentity.FindFirst(ClaimTypes.NameIdentifier).Value);
                    var hasPermissions = dbContext.Set<UserPermission>().Any(x => x.UserId ==
                    userId && x.PermissionId == attribute.Permission);
                    if(!hasPermissions)
                    {
                        context.Result = new ForbidResult();
                    }


                }
            }           

            return Task.FromResult(0);
        }
    }
}
