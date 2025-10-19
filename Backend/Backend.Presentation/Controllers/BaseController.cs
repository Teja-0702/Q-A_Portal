using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 
namespace Backend.Presentation;
 
[ApiController]
[Route("api/[controller]")]
public class BaseApiController : ControllerBase
{
    //    throw new InvalidOperationException("User ID claim not found");
    private int? _userId;
    private int? _role;
 
    protected int CurrentUserId => _userId ??= ParseUserId();
    protected int CurrentUserRole => _role ??= ParseUserRole();
 
    private int ParseUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            throw new InvalidOperationException("User ID claim not found.");
 
        if (int.TryParse(userIdClaim, out int userId))
            return userId;
 
        throw new InvalidOperationException($"User ID claim '{userIdClaim}' is not a valid integer.");
    }
    private int ParseUserRole()
    {
        var userRoleClaim = User.FindFirstValue(ClaimTypes.Role);
        if (string.IsNullOrEmpty(userRoleClaim))
            throw new InvalidOperationException("User Role claim not found.");
        if (int.TryParse(userRoleClaim, out int claimRole))
            return claimRole;
        throw new InvalidOperationException($"User ID claim '{userRoleClaim}' is not a valid integer.");
    }
 
}