using System.Security.Claims;
using Backend.Data;
using Microsoft.AspNetCore.Http;

namespace Backend.Bussiness;

public class ContextAccessor(IHttpContextAccessor httpContextAccessor):IContextAccessor
{
    public string GetCurrentUserId()
    {
        return httpContextAccessor?.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
    }
}