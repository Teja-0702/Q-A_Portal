
namespace shared;

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    // public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; } =UserRole.User;
    public bool IsContributor { get; set; } = false;
    public RequestStatus RoleApprovalStatus { get; set; } = RequestStatus.NotCreated;
    public RequestStatus ContributionRightsStatus{ get; set; }= RequestStatus.NotCreated;
}