import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../app/services/auth.service';
import { QuestionsService } from '../app/services/questions.service';
import { NgIf } from '@angular/common';
import { User } from '../app/Types/User.type';
import { UserService } from '../app/services/user.service';
import { UserRole } from '../app/Enums/UserRole';
import { RequestStatus } from '../app/Enums/RequestStatus';
import { UsersList } from '../users-list/users-list';

@Component({
  selector: 'app-header',
  imports: [RouterLink,NgIf,UsersList],
  providers: [],
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class Header {
  readonly UserRole=UserRole;

  isLoggedIn:boolean=false;
  currUser:User|null=null;
  constructor(public authService:AuthService,private questionService:QuestionsService,private userService:UserService,private router:Router){
   
  }
  ngOnInit():void{
     this.authService.isLogged$.subscribe((isLoggedIn)=>{
      this.isLoggedIn=isLoggedIn;
      console.log("Header logged in status:",isLoggedIn);
    });

    this.userService.currentUser$.subscribe((user)=>{
      this.currUser=user;
    })
  }
  logout():void{
    this.authService.logout();
    this.authService.updateLogInStatus(false);
    this.router.navigate(['home']);
    // this.questionService.getAllQuestions();
    // console.log(this.isLoggedIn);
    // console.log("Logged out successfully");
  }  
}
