using Microsoft.AspNetCore.Mvc;
using shared;
using Backend.Bussiness;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace Backend.Presentation;

[Authorize]
public class UserController(IUserService userService) : BaseApiController
{
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetUserById(int userId)
    {
        var user = await userService.GetUserByIdAsync(userId);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(user);
    }
    [HttpGet()]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await userService.GetAllUsers();
        return Ok(users);
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("users-with-role-pending-or-approved-status")]
    public async Task<IActionResult> GetUsersWithRolePendingOrApprovedStatus()
    {
        // var flg = int.TryParse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value, out int id);
        var res = await userService.GetUsersWithRolePendingOrApprovedStatus(CurrentUserId);
        return Ok(res);

    }
    [Authorize(Roles = "Admin")]
    [HttpGet("users-with-contribution-pending-or-approved-status")]
    public async Task<IActionResult> GetUsersWithContributionPendingOrApprovedStatus()
    {
        // if (int.TryParse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value, out int id))
        // {
            var res = await userService.GetUsersWithContributionPendingOrApprovedStatus(CurrentUserId);
            return Ok(res);
        // }
        // return BadRequest("User ID claim couldnt be parsed");
    }
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginDto loginDto)
    {
        var res = await userService.Login(loginDto);
        return Ok(res);
    }
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserSignupDto registerDto)
    {
        await userService.Register(registerDto);
        return CreatedAtAction(null, new { data = registerDto }, null);
    }
    // [Authorize(Roles = "Admin")]
    [AllowAnonymous]
    [HttpPatch("{userId}/update-role-status")]
    public async Task<IActionResult> UpateUserRole(int userId,[FromBody]RequestStatus status)
    {
        Console.WriteLine(RequestStatus.Revoked);
        Console.WriteLine(status);
        var Id = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        await userService.UpdateRoleRights(userId, status);
        return NoContent();
    }
    //  [Authorize(Roles = "Admin")]
    [AllowAnonymous]
    [HttpPatch("{userId}/update-contribution-rights-status")]
    public async Task<IActionResult> UpateUserContributionRights(int userId,[FromBody]RequestStatus status)
    {
        var Id = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        await userService.UpdateContributionRights(userId, status);
        return NoContent();
    }
    // [HttpPatch("toggle-rights/{userId}")]
    // public async Task<IActionResult> ToggleUserRights(int userId)
    // {
    //     await userService.ToggleUserRightsAsync(userId);
    //     return NoContent();
    // }
    // [Authorize(Roles = "User")]
    // [HttpPatch("role-request")]
    // public async Task<IActionResult> UserRequest()
    // {
    //     await userService.HandleUserRequest(user);
    //     return NoContent();
    // }

    // [Authorize(Roles = "User")]
    // [HttpPatch("contribution-rights-request")]
    // public async Task<IActionResult> AdminRequest()
    // {
    //     await userService.HandleUserRequest(user);
    //     return NoContent();
    // }
    [Authorize(Roles = "User")]
    [HttpPatch("{userId}/contribution-rights-request")]
    public async Task<IActionResult> RaiseContributionRightsUpgradeRequest(int userId)
    {
        await userService.RaiseContributionRightsUpgradeRequest(userId);
        return NoContent();
    }
     [Authorize(Roles = "User")]
    [HttpPatch("{userId}/role-request")]
    public async Task<IActionResult> RaiseRoleRightsUpgradeRequest(int userId)
    {
        await userService.RaiseRoleRightsUpgradeRequest(userId);
        return NoContent();
    }
    // [Authorize(Roles = "Admin")]
    // [HttpPatch("{userId}/degrade-user-role")]
    // public async Task DegradeUserRole(int userId)
    // {
    //     await userService.DegradeUserRoleAsync(userId);
    // }
    // [Authorize(Roles = "Admin")]
    // [HttpPatch("{userId}/reject-user-role")]
    // public async Task RejectUserRole(int userId)
    // {
    //     await userService.RejectUserRoleAsync(userId);
    // }
    // [Authorize(Roles = "Admin")]
    // [HttpPatch("{userId}/upgrade-user-contribution-rights")]
    // public async Task UpgradeUserContributionRights(int userId)
    // {
    //     await userService.UpgradeUserRightsAsync(userId);
    // }
    // [Authorize(Roles = "Admin")]
    // [HttpPatch("{userId}/degrade-user-contribution-rights")]
    // public async Task DegradeUserContributionRights(int userId)
    // {
    //     await userService.DegradeUserRightsAsync(userId);
    // }
    // [Authorize(Roles = "Admin")]
    // [HttpPatch("{userId}/reject-user-contribution-rights")]
    // public async Task RejectUserContributionRights(int userId)
    // {
    //     await userService.RejectUserRightsAsync(userId);
    // }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> DeleteUserById(int userId)
    {
        await userService.DeleteById(userId);
        return NoContent();
    }
    [HttpGet("refreshtoken")]
    public async Task<IActionResult> RegenerateToken()
    {
        // var Id = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var res = await userService.RegenerateToken(CurrentUserId);
        return Ok(res);
    }
}
