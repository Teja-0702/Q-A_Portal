import { Component } from '@angular/core';
import { UserService } from '../app/services/user.service';
import { User } from '../app/Types/User.type';
import { NgForm } from '@angular/forms';
import { NgFor } from '@angular/common';
import { UserRole } from '../app/Enums/UserRole';
import { RequestStatus } from '../app/Enums/RequestStatus';
import { Signalr } from '../app/services/signalr';

@Component({
  selector: 'app-admin-role-status-view',
  imports: [NgFor],
  templateUrl: './admin-role-status-view.html',
  styleUrl: './admin-role-status-view.css'
})
export class AdminRoleStatusView {
  // readonly ContributionRightsStatus = ContributionRightsStatus;
  readonly RequestStatus = RequestStatus;
  readonly UserRole = UserRole;

  usersWithRoleStatus: User[] = [];
  currUser: User | null = null;

  constructor(private userService: UserService, private signalr: Signalr) {
    this.userService.getUsersWithRolePendingOrApprovedStatus();
  }
  ngOnInit() {
    // this.signalr.startConnection();
    this.userService.currentUser$.subscribe((user) => {
      this.currUser = user;
    })
    this.userService.usersWithRolePendingOrApprovedStatus$.subscribe((users) => {
      this.usersWithRoleStatus = users;
    })
  }
  approve(user: User) {
    // user.role = UserRole.Admin;
    // user.roleApprovalStatus = RequestStatus.Approved;
    // user.isContributor = true;
    // user.contributionRightsStatus = RequestStatus.Approved;
    
    this.userService.RoleUpdateRequest(user.id,RequestStatus.Approved).subscribe({
      next: () => {
        user.roleApprovalStatus = RequestStatus.Approved;
        this.userService.updateUsersWithRoles(this.usersWithRoleStatus);
        // this.signalr.stopConnection();
      },
      error: () => {
        console.log("user role couldnt be updated");
        // this.signalr.stopConnection();
      }
    });
  }
  reject(user: User) {
    // user.roleApprovalStatus = RequestStatus.Rejected;
    this.userService.RoleUpdateRequest(user.id,RequestStatus.Rejected).subscribe({
      next: () => {
        user.roleApprovalStatus = RequestStatus.Rejected;
        var newusers = this.usersWithRoleStatus.filter(u => u.id != user.id);
        this.userService.updateUsersWithRoles(newusers);
      },
      error: (err) => {
        console.log("user request couldnt be rejected", err);
      }
    });
  }
  revoke(user: User) {
    alert(RequestStatus.Revoked);
    // user.roleApprovalStatus = RequestStatus.Revoked;
    // user.role = UserRole.User;
    // user.isContributor = false;
    // user.RoleApprovalStatus = RequestStatus.Revoked;
    // user.contributionRightsStatus = RequestStatus.NotCreated;
    this.userService.RoleUpdateRequest(user.id,RequestStatus.Revoked).subscribe({
      next: () => {
        var newusers = this.usersWithRoleStatus.filter(u => u.id != user.id);
        this.userService.updateUsersWithRoles(newusers);
        //  this.signalr.startConnection()
      },
      error: (error) => {
        console.log("user role request couldnt be revoked", error);
      }
    })
  }
}
