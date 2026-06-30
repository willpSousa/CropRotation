using System.Security.Claims;
using CropRotation.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CropRotation.Infrastructure.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public int UserId
    {
        get
        {
            var sub = User?.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? User?.FindFirstValue("sub");
            return int.TryParse(sub, out var id) ? id : 0;
        }
    }

    public bool IsAdmin =>
        User?.IsInRole("Admin") ?? false;
}
