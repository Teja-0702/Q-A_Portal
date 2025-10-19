import { RequestStatus } from "../Enums/RequestStatus";
import { UserRole } from "../Enums/UserRole";

export interface User{
    id: number;
    name: string;
    email: string;
    role: UserRole;   
    isContributor: boolean;
    roleApprovalStatus: RequestStatus;
    contributionRightsStatus: RequestStatus;
}



// namespace shared;

// public class UserDto
// {
//     public int Id { get; set; }
//     public string Name { get; set; } = string.Empty;
//     public string Email { get; set; } = string.Empty;
//     public string Password { get; set; } = string.Empty;
//     public string Role { get; set; } = "User";
//     public bool IsContributor { get; set; } = false;
//     public string roleApprovalStatus { get; set; } = RoleApprovalStatus.NotCreated.ToString();
//     public string contributionRightsStatus{ get; set; }= ContributionRightsStatus.NotCreated.ToString();
// }