import { Component } from '@angular/core';
import { User } from '../app/Types/User.type';
import { UserService } from '../app/services/user.service';
import { NgFor } from '@angular/common';
import { RequestStatus } from '../app/Enums/RequestStatus';
import { UserRole } from '../app/Enums/UserRole';
import { Signalr } from '../app/services/signalr';

@Component({
  selector: 'app-admin-contribution-status-view',
  imports: [NgFor],
  templateUrl: './admin-contribution-status-view.html',
  styleUrl: './admin-contribution-status-view.css'
})
export class AdminContributionStatusView {
  // readonly ContributionRightsStatus = ContributionRightsStatus;
  readonly RequestStatus = RequestStatus;
  readonly UserRole = UserRole;
  usersWithContributionStatus: User[] = [];
  currUser: User | null = null;
  constructor(private userService: UserService, private signalr: Signalr) {
    this.userService.getUsersWithContributionPendingOrApprovedStatus();
  }
  ngOnInit() {
    // this.signalr.startConnection();
    this.userService.currentUser$.subscribe((user) => {
      this.currUser = user;
    })
    this.userService.usersWithContributionPendingOrApprovedStatus$.subscribe((users) => {
      this.usersWithContributionStatus = users;
      // console.log(users);
    })
  }
  approve(user: User) {
    // user.isContributor = true;
    // user.contributionRightsStatus = RequestStatus.Approved;
    this.userService.ContributionRightsUpdateRequest(user.id,RequestStatus.Approved).subscribe({
      next: () => {
        user.contributionRightsStatus = RequestStatus.Approved;
        this.userService.updateUsersWithContribution(this.usersWithContributionStatus);
        //  this.signalr.startConnection()
      },
      error: (err) => {
        console.log(err);
      }
    });
  }
  reject(user: User) {
    // user.contributionRightsStatus = RequestStatus.Rejected;
    this.userService.ContributionRightsUpdateRequest(user.id,RequestStatus.Rejected).subscribe({
      next: () => {
        user.contributionRightsStatus=RequestStatus.Rejected;
        var newusers = this.usersWithContributionStatus.filter(u => u.id != user.id);
        this.userService.updateUsersWithContribution(newusers);
      },
      error: (err) => {
        console.log(err);
      }
    });
  }
  revoke(user: User) {
    // user.isContributor = false;
    // user.contributionRightsStatus = RequestStatus.Revoked;
    this.userService.ContributionRightsUpdateRequest(user.id,RequestStatus.Revoked).subscribe({
      next: () => {
        user.contributionRightsStatus = RequestStatus.Revoked;
        var newusers = this.usersWithContributionStatus.filter(u => u.id != user.id);
        this.userService.updateUsersWithContribution(newusers);
        //  this.signalr.startConnection()
      },
      error: (err) => {
        console.log(err);
      }
    });
  }
}
