import { Component } from '@angular/core';
import { Login } from '../login/login';
import { Signup } from '../signup/signup';
import { RouterLink, RouterOutlet } from '@angular/router';
import { Header } from '../header/header';
import { Main } from '../main/main';
import { UserService } from '../app/services/user.service';
import { User } from '../app/Types/User.type';
import { NgIf } from '@angular/common';
import { Profilepage } from '../profilepage/profilepage';
import { Signalr } from '../app/services/signalr';

@Component({
  selector: 'app-home',
  imports: [Login,Signup,RouterOutlet,RouterLink,Header,Main,NgIf,Profilepage],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {
  currUser:User|null=null;
  constructor(private userService:UserService,private signalr:Signalr){}
  ngOnInit(){
    this.signalr.startConnection();
    this.userService.currentUser$.subscribe((user)=>{
      this.currUser=user;
    })
  }
  clicked(){
    console.log("click");
  }
  ngOnDestroy(){
    this.signalr.stopConnection();
  }
}
