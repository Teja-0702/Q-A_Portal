using Backend.Data;
using Microsoft.EntityFrameworkCore;
using shared;
namespace Backend.Data;

public class UserRepository : GenericRepo<User>, IUserRepo
{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    // public  async Task<IEnumerable<User>> GetAllAsync()
    //     =>await base.GetAllAsync();

    // public  async Task<User?> GetByIdAsync(int id)
    // => await base.GetByIdAsync(id);

    // public  async Task AddAsync(User user)
    // {
    //     await base.AddAsync(user);
    // }
    // public async Task<User?> GetUserbyEmail(string email)
    // {
    //     return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    // }
    // public async Task<User[]> GetUsersWithRolePendingOrApprovedStatus(int currUserId)
    // {
    //     return await _context.Users
    //     .Where(u => (u.RoleApprovalStatus == RequestStatus.Pending || u.RoleApprovalStatus == RequestStatus.Approved) && u.Id != currUserId)
    //     .ToArrayAsync();
    // }
    // public async Task<User[]> GetUsersWithContributionPendingOrApprovedStatus(int currUserId)
    // {
    //     return await _context.Users
    //     .Where(u => (u.ContributionRightsStatus == RequestStatus.Pending || u.ContributionRightsStatus == RequestStatus.Approved) && u.Id != currUserId)
    //     .ToArrayAsync();
    // }
    // public async Task RaiseRoleUpgradeRequest(int userId)
    // {
    //     var user = await _context.Users.FindAsync(userId);
    //     if (user == null)
    //     {
    //         throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     }
    //     user.RoleApprovalStatus = RoleApprovalStatus.Pending;
    //     await _context.SaveChangesAsync();
    // }
    // public async Task RaiseContributionRightsUpgradeRequest(int userId)
    // {
    //     var user = await _context.Users.FindAsync(userId);
    //     if (user == null)
    //     {
    //         throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     }
    //     user.ContributionRightsStatus = ContributionRightsStatus.Pending;
    //     await _context.SaveChangesAsync();
    // }
    // public async Task UpgradeUserRoleAsync(int userId)
    // {
    //     var user = await _context.Users.FindAsync(userId);
    //     if (user == null)
    //     {
    //         throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     }
    //     user.Role = UserRole.Admin;
    //     user.RoleApprovalStatus = RoleApprovalStatus.Approved;
    //     user.IsContributor = true;
    //     user.ContributionRightsStatus = ContributionRightsStatus.Approved;
    //     await _context.SaveChangesAsync();
    // }
    // public async Task DegradeUserRoleAsync(int userId)
    // {
       
    //     await _context.SaveChangesAsync();
    // }
    // public async Task RejectUserRoleAsync(int userId)
    // {
    //     var user = await _context.Users.FindAsync(userId);
    //     if (user == null)
    //     {
    //         throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     }
    //     // user.Role = "User";
    //     user.RoleApprovalStatus = RoleApprovalStatus.Rejected;
    //     // user.ContributionRightsStatus = "NotCreated";
    //     await _context.SaveChangesAsync();
    // }

    // public async Task UpgradeUserRightsAsync(int userId)
    // {
    //     var user = await _context.Users.FindAsync(userId);
    //     if (user == null)
    //     {
    //         throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     }
    //     user.IsContributor = true;
    //     user.ContributionRightsStatus = ContributionRightsStatus.Approved;
    //     await _context.SaveChangesAsync();
    // }
    // public async Task degradeUserRightsAsync(int userId)
    // {
    //     var user = await _context.Users.FindAsync(userId);
    //     if (user == null)
    //     {
    //         throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     }
    //     user.IsContributor = false;
    //     user.ContributionRightsStatus = ContributionRightsStatus.Revoked;
    //     await _context.SaveChangesAsync();
    // }

    // public async Task RejectUserRightsAsync(int userId)
    // {
    //     var user = await _context.Users.FindAsync(userId);
    //     if (user == null)
    //     {
    //         throw new KeyNotFoundException($"User with ID {userId} not found.");
    //     }
    //     // user.IsContributor = true;
    //     user.ContributionRightsStatus = ContributionRightsStatus.Rejected;
    //     await _context.SaveChangesAsync();
    // }

    // public async Task DeleteAsync(int id)
    // {
    //     var product = await _context.Users.FindAsync(id);
    //     if (product != null)
    //     {
    //         _context.Users.Remove(product);
    //         await _context.SaveChangesAsync();
    //     }
    // }

    public async Task<bool> ExistsAsync(string email)
        => await _context.Users.AnyAsync(p => p.Email == email);
        
}
