import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { User } from '../Types/User.type';
import { BehaviorSubject } from 'rxjs';
import { JsonPipe } from '@angular/common';
import { Signalr } from './signalr';
import { UserRole } from '../Enums/UserRole';
import { RequestStatus } from '../Enums/RequestStatus';
import {baseUrl} from "../../Assets/Config.json";

@Injectable({
  providedIn: 'root'
})
export class UserService {
  // private baseUrl =baseurl;
  private user = sessionStorage.getItem("user");
  private currUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currUserSubject.asObservable();

  private usersWithRolePendingOrApprovedStatusSubject = new BehaviorSubject<User[]>([]);
  public usersWithRolePendingOrApprovedStatus$ = this.usersWithRolePendingOrApprovedStatusSubject.asObservable();

  private usersWithContributionPendingOrApprovedStatusSubject = new BehaviorSubject<User[]>([]);
  public usersWithContributionPendingOrApprovedStatus$ = this.usersWithContributionPendingOrApprovedStatusSubject.asObservable();

  private allUsersSubject = new BehaviorSubject<User[]>([]);
  public allUsers$ = this.allUsersSubject.asObservable();

  constructor(private http: HttpClient, private signalr: Signalr) {
    if (this.user != null) {
      var res = JSON.parse(this.user);
      this.currUserSubject.next(res);
    }
    // signalr.userUpdated.subscribe((res)=>{
    //   if(res==0){

    //   }
    //   // this.setCurrentUser(res.user);
    //   console.log("user is changed");
    // })
  }


  getAllUsers() {
    this.http.get<User[]>(baseUrl).subscribe((users) => {
      this.allUsersSubject.next(users);
    })
  }

  setCurrentUser(user: User) {
    // console.log("current user:", user);

    // this.getUserById(userId).subscribe((res) => {
    sessionStorage.setItem("user", JSON.stringify(user));
    this.currUserSubject.next(user);
    // })
  }
  removeCurrentUser() {
    sessionStorage.removeItem("user");
    this.currUserSubject.next(null);
  }

  getUserById(userId: number) {
    return this.http.get<User>(`${baseUrl}/` + userId);
  }

  getUsersWithRolePendingOrApprovedStatus() {
    this.http.get<User[]>(baseUrl + "/User/users-with-role-pending-or-approved-status").subscribe((users) => {
      this.usersWithRolePendingOrApprovedStatusSubject.next(users);
      console.log(users);
    });
  }

  getUsersWithContributionPendingOrApprovedStatus() {
    this.http.get<User[]>(baseUrl + "/User/users-with-contribution-pending-or-approved-status").subscribe((users) => {
      this.usersWithContributionPendingOrApprovedStatusSubject.next(users);
      console.log(users);
    });
  }

  updateUsersWithRoles(users: User[]) {
    this.usersWithRolePendingOrApprovedStatusSubject.next([...users]);
  }
  updateUsersWithContribution(users: User[]) {
    this.usersWithContributionPendingOrApprovedStatusSubject.next(users);
  }

  raiseRequestForRoleUpgrade(user: User) {
    return this.http.patch(`${baseUrl}/User/${user.id}/role-request`, {});
  }
  raiseRequestForContributionRights(user:User){
    return this.http.patch(`${baseUrl}/User/${user.id}/contribution-rights-request`,{});
  }
  RoleUpdateRequest(userId:Number,status:RequestStatus) {
    
    return this.http.patch(`${baseUrl}/User/${userId}/update-role-status`,status );
  }
  ContributionRightsUpdateRequest(userId:Number,status:RequestStatus) {
    return this.http.patch(`${baseUrl}/User/${userId}/update-contribution-rights-status`,status);
  }
  // degradeUserRole(userId: number) {
  //   return this.http.patch(`${this.baseUrl}/${userId}/degrade-user-role`, {});
  // }
  // rejectUserRole(userId: number) {
  //   return this.http.patch(`${this.baseUrl}/${userId}/reject-user-role`, {});
  // }
  // upgradeUserContributionRights(userId: number) {
  //   return this.http.patch(`${this.baseUrl}/${userId}/upgrade-user-contribution-rights`, {});
  // }
  // degradeUserContributionRights(userId: number) {
  //   return this.http.patch(`${this.baseUrl}/${userId}/degrade-user-contribution-rights`, {});
  // }
  // rejectUserContributionRights(userId: number) {
  //   return this.http.patch(`${this.baseUrl}/${userId}/reject-user-contribution-rights`, {});
  // }

  deleteUserById(userId: number) {
    return this.http.delete(`${baseUrl}/User/${userId}`);
  }
  updateUsersAfterDelete(users: User[]) {
    this.allUsersSubject.next(users);
  }
}
