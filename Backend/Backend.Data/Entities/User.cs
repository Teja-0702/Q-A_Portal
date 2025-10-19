using shared;
namespace Backend.Data
{
    public class User:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public RequestStatus RoleApprovalStatus { get; set; } = RequestStatus.NotCreated;
        public bool IsContributor { get; set; } = false;
        public RequestStatus ContributionRightsStatus{ get; set; }= RequestStatus.NotCreated;
        public List<Question> Questions { get; set; } = [];
        public List<Answer> Answers { get; set; } = [];
    }
}