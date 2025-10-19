import { Component } from '@angular/core';
import { UserService } from '../app/services/user.service';
import { User } from '../app/Types/User.type';
import { NgForm } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { errorContext } from 'rxjs/internal/util/errorContext';
import { UserRole } from '../app/Enums/UserRole';

@Component({
  selector: 'app-users-list',
  imports: [NgFor,NgIf],
  templateUrl: './users-list.html',
  styleUrl: './users-list.css'
})
export class UsersList {
  users:User[]=[];
  readonly UserRole=UserRole;
  currUser:User|null=null;
  constructor(private userservice:UserService){
    userservice.getAllUsers();
  }
  ngOnInit(){
    this.userservice.allUsers$.subscribe({
      next:(data)=>{
        this.users=data;
      }
    })
    this.userservice.currentUser$.subscribe((user)=>{
      this.currUser=user;
    })
  }
  deleteUser(id:number){
    this.userservice.deleteUserById(id).subscribe({
      next:()=>{
        console.log("user successfully deleted!!");
        var usersAfterDelete=this.users.filter(u=>u.id!=id);
        this.userservice.updateUsersAfterDelete(usersAfterDelete);
      },
      error:(err)=>{
        alert(err.msg);
      }
    })
  }
}
