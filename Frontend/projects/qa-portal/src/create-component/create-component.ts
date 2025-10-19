import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Question } from '../app/Types/Question.type';
import { UserService } from '../app/services/user.service';
import { User } from '../app/Types/User.type';
import { QuestionsService } from '../app/services/questions.service';
import { Router } from '@angular/router';
import { NgIf } from '@angular/common';

@Component({
  selector: 'app-create-component',
  imports: [FormsModule,NgIf],
  templateUrl: './create-component.html',
  styleUrl: './create-component.css'
})
export class CreateComponent {
  currUser:User|null=null;
  submitted = false;
  content:string="";
  constructor(private userService:UserService,private questionService:QuestionsService,private router:Router){}
  ngOnInit(){
    this.userService.currentUser$.subscribe((user)=>{
      this.currUser=user;
      console.log("current user:",user);
    })
  }
  onSubmit(form: any) {
    console.log('Question submitted:',this.currUser);
    if (form.valid && this.currUser!=null) {
      const {content}=form.value;
      console.log('Question submitted:');
      
      this.questionService.postQuestion(content,this.currUser.id).subscribe({
              next: () => {
                this.router.navigate(['/home']); 
              },
              error: (error) => {
                console.log(error);
                console.log(form.value);
                alert('couldnt post the question try again!');
              }
            });

      this.submitted = true;
    }
  }
}
