using Backend.Data;
using shared;

namespace Backend.Bussiness;

public interface IUserService
{
    Task<UserDto[]> GetAllUsers();
    Task<User?> GetUserByIdAsync(int userId);
    Task<UserDto[]> GetUsersWithRolePendingOrApprovedStatus(int currUserId);
    Task<UserDto[]> GetUsersWithContributionPendingOrApprovedStatus(int currUserId);
    Task<AuthDto> Login(UserLoginDto user);
    Task Register(UserSignupDto user);
    // Task HandleUserRequest(UserDto user);
    Task RaiseRoleRightsUpgradeRequest(int userId);
    Task RaiseContributionRightsUpgradeRequest(int userId);
    Task UpdateRoleRights(int userId, RequestStatus status);
    Task UpdateContributionRights(int userId, RequestStatus status);
    // Task UpgradeUserRoleAsync(int userId);
    // Task DegradeUserRoleAsync(int userId);
    // public Task ToggleUserRightsAsync(int userId);
    // Task UpgradeUserRightsAsync(int userId);
    // Task DegradeUserRightsAsync(int userId);
    // Task RejectUserRightsAsync(int userId);
    // Task RejectUserRoleAsync(int userId);
    Task DeleteById(int id);
    Task<AuthDto> RegenerateToken(int id);
   
}