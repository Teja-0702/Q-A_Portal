using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Backend.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using shared;

namespace Backend.Bussiness;

public class UserService(IUserRepo repository, IMapper mapper, IConfiguration configuration, IPasswordService passwordService, IHubContext<UserUpdatesHub> hubContext) : IUserService
{
    public async Task<AuthDto> Login(UserLoginDto userDto)
    {
        var users = repository.GetAll();
        var user = await repository.GetAll().Where(u => u.Email == userDto.Email).FirstOrDefaultAsync(); ;
        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }
        else if (!passwordService.VerifyPassword(user.Password, userDto.Password))
        {
            throw new UnauthorizedAccessException("password is invalid");
        }
        var authDto = mapper.Map<AuthDto>(user);
        var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Role, user.Role.ToString()),
                new("IsContributor", user.IsContributor.ToString()),
            };
        var secretKey = configuration["JwtSettings:SecretKey"]
        ?? throw new InvalidOperationException("JWT Secret is not configured in appsettings.json"); ;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: null,
            audience: null,
            claims: claims,
            signingCredentials: creds);
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        authDto.AccessToken = tokenString;
        // authDto.RefreshToken = GenerateRefreshToken();
        return authDto;
    }
    public async Task<AuthDto> RegenerateToken(int id)
    {
        AuthDto dto = new();
        // id??throw new InvalidOperationException("")
        var user = await repository.GetByIdAsync(id) ?? throw new UnauthorizedAccessException("Invalid email or password.");
        var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Role, user.Role.ToString()),
                new("IsContributor", user.IsContributor.ToString()),
            };
        var secretKey = configuration["JwtSettings:SecretKey"]
   ?? throw new InvalidOperationException("JWT Secret is not configured in appsettings.json"); ;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: null,
            audience: null,
            claims: claims,
            signingCredentials: creds);
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        dto.User = mapper.Map<UserDto>(user);
        dto.AccessToken = tokenString;
        return dto;
    }
    public async Task Register(UserSignupDto userdto)
    {
        var allUsers = await repository.GetAll().ToListAsync();
        userdto.Password = passwordService.HashPassword(userdto.Password);
        var user = mapper.Map<User>(userdto);
        var existingUser = await repository.GetByIdAsync(user.Id);
        Console.WriteLine(allUsers.Count);
        if (existingUser != null)
        {
            throw new UserAlreadyExistsException("user already exists.Try with different credentials");
        }
        if (allUsers.Count == 0)
        {
            user.Role = UserRole.Admin;
            user.RoleApprovalStatus = RequestStatus.Approved;
            user.IsContributor = true;
            user.ContributionRightsStatus = RequestStatus.Approved;
        }
        await repository.AddAsync(user);
    }

    // public async Task<AuthDto> GenerateRefreshToken()
    // {

    // }
    public async Task SendTokenToClient(int userId)
    {
        var res = await RegenerateToken(userId);
        await hubContext.Clients.User(userId.ToString()).SendAsync("ReceiveUserUpdate", 0);
        Console.WriteLine("new token is being sent for the user:");
        Console.Write(userId);
    }
    public string GenerateRefreshToken()
    {
        // Generate 64 bytes of cryptographically secure random data
        var randomNumber = new byte[64];
        RandomNumberGenerator.Fill(randomNumber);

        // Convert to Base64 string (URL-safe)
        return Convert.ToBase64String(randomNumber);
    }
    // public async Task UpgradeUserRoleAsync(int userId)
    // {
    //     var user= await repository.GetByIdAsync(userId) ?? throw new KeyNotFoundException("user could not be found");
    //     user.Role = UserRole.Admin;
    //     user.RoleApprovalStatus = RequestStatus.Approved;
    //     user.IsContributor = true;
    //     user.ContributionRightsStatus = RequestStatus.Approved;
    //     await repository.UpdateAsync(user);
    //     // await repository.UpgradeUserRoleAsync(userId);
    //     await SendTokenToClient(userId);
    // }
    // public async Task DegradeUserRoleAsync(int userId)
    // {
    //     var user = await repository.GetByIdAsync(userId) ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     user.Role = UserRole.User;
    //     user.IsContributor = false;
    //     user.RoleApprovalStatus = RequestStatus.Revoked;
    //     user.ContributionRightsStatus = RequestStatus.NotCreated;
    //     await repository.UpdateAsync(user);
    //     // await repository.DegradeUserRoleAsync(userId);
    //     await SendTokenToClient(userId);
    // }
    // public async Task RejectUserRoleAsync(int userId)
    // {
    //     var user = await repository.GetByIdAsync(userId) ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     // user.Role = "User";
    //     user.RoleApprovalStatus = RequestStatus.Rejected;
    //     await repository.UpdateAsync(user);
    //     // await repository.RejectUserRoleAsync(userId);
    // }
    public async Task<User?> GetUserByIdAsync(int userId)
    {
        return await repository.GetByIdAsync(userId);
    }
    public async Task<UserDto[]> GetUsersWithRolePendingOrApprovedStatus(int currUserId)
    {
        // var users = await repository.GetUsersWithRolePendingOrApprovedStatus(currUserId);
        var users = await repository.GetAll().Where(u => (u.RoleApprovalStatus == RequestStatus.Pending || u.RoleApprovalStatus == RequestStatus.Approved) && u.Id != currUserId).ToArrayAsync();
        // users.where()
        return mapper.Map<UserDto[]>(users);
    }
    public async Task<UserDto[]> GetUsersWithContributionPendingOrApprovedStatus(int currUserId)
    {
        // var users = await repository.GetUsersWithContributionPendingOrApprovedStatus(currUserId);
        var users = await repository.GetAll().Where(u => (u.ContributionRightsStatus == RequestStatus.Pending || u.ContributionRightsStatus == RequestStatus.Approved) && u.Id != currUserId).ToArrayAsync();
        return mapper.Map<UserDto[]>(users);
    }

    // public async Task UpdateUser()
    // {

    // }

    // public async Task UpgradeUserRightsAsync(int userId)
    // {
    //     var user = await repository.GetByIdAsync(userId) ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     user.IsContributor = true;
    //     user.ContributionRightsStatus = RequestStatus.Approved;
    //     await repository.UpdateAsync(user);
    //     // await repository.UpgradeUserRightsAsync(userId);
    //     await SendTokenToClient(userId);
    // }
    // public async Task DegradeUserRightsAsync(int userId)
    // {
    //     var user = await repository.GetByIdAsync(userId) ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     user.IsContributor = false;
    //     user.ContributionRightsStatus = RequestStatus.Revoked;
    //     await repository.UpdateAsync(user);
    //     // await repository.degradeUserRightsAsync(userId);
    //     await SendTokenToClient(userId);
    // }
    // public async Task RejectUserRightsAsync(int userId)
    // {
    //     var user = await repository.GetByIdAsync(userId) ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     // user.IsContributor = true;
    //     user.ContributionRightsStatus = RequestStatus.Rejected;
    //     await repository.UpdateAsync(user);
    //     // await repository.RejectUserRightsAsync(userId);
    // }
    // public async Task HandleUserRequest(UserDto userdto)
    // {
    //     // var user = mapper.Map<User>(userdto);
    //     var user = await repository.GetByIdAsync(userdto.Id) ?? throw new KeyNotFoundException("user not found");
    //     user.ContributionRightsStatus = userdto.ContributionRightsStatus;
    //     user.IsContributor = userdto.IsContributor;
    //     user.RoleApprovalStatus = userdto.RoleApprovalStatus;
    //     user.Role = userdto.Role;
    //     await repository.UpdateAsync(user);
    //     // await repository.RaiseRoleUpgradeRequest(userId);
    // }
    public async Task RaiseRoleRightsUpgradeRequest(int userId)
    {
        var user = await repository.GetByIdAsync(userId) ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
        user.RoleApprovalStatus = RequestStatus.Pending;
        await repository.UpdateAsync(user);
    }
    public async Task RaiseContributionRightsUpgradeRequest(int userId)
    {
        var user = await repository.GetByIdAsync(userId) ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
        user.ContributionRightsStatus = RequestStatus.Pending;
        await repository.UpdateAsync(user);
        // await repository.RaiseContributionRightsUpgradeRequest(userId);
    }
    public async Task UpdateRoleRights(int userId, RequestStatus status)
    {
        var user = await repository.GetByIdAsync(userId) ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
        if (status == RequestStatus.Approved)
        {
            user.RoleApprovalStatus = RequestStatus.Approved;
            // user.ContributionRightsStatus = RequestStatus.Approved;
            user.Role = UserRole.Admin;
            // user.IsContributor = true;
            await SendTokenToClient(userId);
        }
        if (status == RequestStatus.Rejected)
        {
            user.RoleApprovalStatus = RequestStatus.Rejected;
        }
        if (status == RequestStatus.Revoked)
        {
            user.RoleApprovalStatus = RequestStatus.Revoked;
            user.ContributionRightsStatus = RequestStatus.NotCreated;
            user.Role = UserRole.User;
            user.IsContributor = false;
            await SendTokenToClient(userId);
        }
        await repository.UpdateAsync(user);
    }
    public async Task UpdateContributionRights(int userId, RequestStatus status)
    {
        var user = await repository.GetByIdAsync(userId) ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
        if (status == RequestStatus.Approved)
        {
            user.ContributionRightsStatus = RequestStatus.Approved;
            // user.ContributionRightsStatus = RequestStatus.Approved;
            // user.Role = UserRole.Admin;
            user.IsContributor = true;
            await SendTokenToClient(userId);
        }
        if (status == RequestStatus.Rejected)
        {
            user.ContributionRightsStatus = RequestStatus.Rejected;
        }
        if (status == RequestStatus.Revoked)
        {
            // user.RoleApprovalStatus = RequestStatus.Revoked;
            user.ContributionRightsStatus = RequestStatus.Revoked;
            // user.Role = UserRole.User;
            user.IsContributor = false;
            await SendTokenToClient(userId);
        }
        await repository.UpdateAsync(user);
    }
    // public async Task<UserDto[]> GetAllUsers()
    // {
    //     var users = await repository.GetAllAsync();
    //     return mapper.Map<UserDto[]>(users);
    // }

    public async Task DeleteById(int id)
    {
        await repository.DeleteAsync(id);
    }
    public async Task<UserDto[]> GetAllUsers()
    {
        var users = await repository.GetAll().ToArrayAsync();
        return mapper.Map<UserDto[]>(users);
    }
}
