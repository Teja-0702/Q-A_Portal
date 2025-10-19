import { NgIf } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../app/services/auth.service';
import { LoginResponse } from '../app/Types/LoginResponse.type';
import { UserService } from '../app/services/user.service';
import { QuestionsService } from '../app/services/questions.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule, NgIf,RouterLink,RouterOutlet],
  providers: [],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  canLogIn:boolean=true;
  constructor(
    private authService: AuthService,
    private router: Router,
    private userService:UserService,
    private questionService:QuestionsService
  ) {}
  onSubmit(form: NgForm) {
    if (form.valid) {
      const { email, password } = form.value;

      this.authService.login(email, password).subscribe({
        next: (response: LoginResponse) => {
          console.log('Login successful!', response);
          this.authService.saveToken(response.AccessToken);
          this.authService.updateLogInStatus(true);
          this.userService.setCurrentUser(response.user);
          this.router.navigate(['/home']); 
          this.canLogIn=true;
        },
        error: (error) => {
          console.error('Login failed:', error);
          console.log(form.value);
          this.canLogIn=false;
          
          // alert('Login failed. Please check your credentials and try again.');
        }
      });
    } else {
      console.log('Form is invalid');
    }
  }
}
