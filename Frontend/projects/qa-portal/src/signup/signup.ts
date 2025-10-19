import { NgIf } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { AuthService } from '../app/services/auth.service';
import { UserService } from '../app/services/user.service';
import { Router } from '@angular/router';
import { QuestionsService } from '../app/services/questions.service';

@Component({
  selector: 'app-signup',
  imports: [FormsModule,NgIf],
  providers: [],
  templateUrl: './signup.html',
  styleUrl: './signup.css'
})
export class Signup {
  constructor(private authService:AuthService,private userService:UserService,private router:Router,private questionService:QuestionsService){}
  onSubmit(form:NgForm){
    if(form.valid){
      const {name,email,password}=form.value;
      this.authService.signup(name,email,password).subscribe({
        next:(response)=>{
          console.log('Signup successful!',response);
          this.authService.login(email,password).subscribe({
            next:(loginResponse)=>{
              console.log('Login successful after signup!',loginResponse);
              this.authService.saveToken(loginResponse.AccessToken);
              this.userService.setCurrentUser(loginResponse.user);
              this.authService.updateLogInStatus(true);
              this.router.navigate(['/home']);}
          });
        },
        error:(error)=>{
          console.error('Signup failed:',error);
          alert('Signup failed. Please try again.');
        }
      });
    } else{
      console.log('Form is invalid'); 
    }
  }
}
