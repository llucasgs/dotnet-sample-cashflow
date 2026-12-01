using System;
using System.Security.Claims;
using AppProject.Core.Contracts;

namespace AppProject.Core.API.Auth;

public class UserContext(
    IHttpContextAccessor httpContextAccessor)
    : IUserContext
{
    private UserInfo? currentUser;

    public Task<UserInfo> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        if (this.currentUser != null)
        {
            return Task.FromResult(this.currentUser);
        }

        var claimsPrincipal = httpContextAccessor.HttpContext?.User;

        var name = claimsPrincipal?.FindFirstValue("name") ?? string.Empty;
        var email = claimsPrincipal?.FindFirstValue(ClaimTypes.Email)
            ?? claimsPrincipal?.FindFirstValue("email")
            ?? string.Empty;

        this.currentUser = new UserInfo
        {
            UserName = name,
            Email = email
        };

        return Task.FromResult(this.currentUser);
    }
}
