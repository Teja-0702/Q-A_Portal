import { Component } from '@angular/core';
import { UserService } from '../app/services/user.service';
import { User } from '../app/Types/User.type';
import { DatePipe, LowerCasePipe, NgClass, NgFor, NgIf, TitleCasePipe } from '@angular/common';
import { UserRole } from '../app/Enums/UserRole';
import { RequestStatus } from '../app/Enums/RequestStatus';
@Component({
  selector: 'app-profilepage',
  imports: [TitleCasePipe, NgIf, NgFor, NgClass, LowerCasePipe],
  templateUrl: './profilepage.html',
  styleUrl: './profilepage.css'
})
export class Profilepage {
  //  readonly ContributionRightsStatus = ContributionRightsStatus;
  readonly RequestStatus = RequestStatus;
  readonly UserRole = UserRole;
  currUser: User | null = null;
  currentUserId: number | null = null;
  usersWithContributionStatus: User[] = [];

  //  isDropdownOpen = false;
  constructor(private userService: UserService) {
    console.log("welcome");
  }
  ngOnInit() {
    this.getCurrentUser();
    // this.userService.getUsersWithContributionPendingOrApprovedStatus();
  }
  getCurrentUser() {
    this.userService.currentUser$.subscribe((user) => {
      this.currUser = user;
    })

    // this.userService.usersWithContributionPendingOrApprovedStatus$.subscribe((users)=>{
    //   this.usersWithContributionStatus=users;
    // })
  }
  requestRole() {
    if (this.currUser != null) {
      this.currUser!.roleApprovalStatus = RequestStatus.Pending;
      this.userService.raiseRequestForRoleUpgrade(this.currUser).subscribe({
        next: () => {
          console.log("request raised for role upgrade");
          // this.userService.setCurrentUser(this.currUser!.id);
          if (this.currUser != null)
            this.userService.setCurrentUser(this.currUser);
        },
        error: (error) => {
          console.log("request failed:", error);
        }
      })
    }

  }
  requestContributionRights() {
    if (this.currUser != null) {
      this.currUser!.contributionRightsStatus = RequestStatus.Pending;
      this.userService.raiseRequestForContributionRights(this.currUser).subscribe({
        next: () => {
          console.log("request raised for role upgrade");
          if (this.currUser != null)
            this.userService.setCurrentUser(this.currUser);
        },
        error: (error) => {
          console.log("request failed:", error);
        }
      })
    }

  }
}
