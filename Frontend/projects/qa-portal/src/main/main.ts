import { Component } from '@angular/core';
import { QuestionsService } from '../app/services/questions.service';
import { Question } from '../app/Types/Question.type';
import { NgFor } from '@angular/common';
import { Conversation } from '../conversation/conversation';
import { FormsModule } from '@angular/forms';
import { QuestionWithAnswer } from '../app/Types/QuestionWithAnswer.type';
import { AuthService } from '../app/services/auth.service';
import { Router } from '@angular/router';
import { User } from '../app/Types/User.type';
import { UserService } from '../app/services/user.service';

@Component({
  selector: 'app-main',
  imports: [NgFor,Conversation,  FormsModule],
  providers:[],
  templateUrl: './main.html',
  styleUrl: './main.css'
})
export class Main {
  questions:Question[]=[];
  quesCopy:Question[]=[];
  questionsWithAnswers:QuestionWithAnswer[]=[];
  currUser:User|null=null;
  isLogged:boolean=false;
  constructor(private questionService:QuestionsService,private authService:AuthService,private router:Router){
    questionService.getAllQuestions();
    // questionService.getAllQuestionsWithAnswers();
  }
  ngOnInit(): void {
    this.questionService.questions$.subscribe((data)=>{
      this.questions=data;
      this.quesCopy=data;
      // console.log(data);
    });
    
    
    // this.questionService.questionsWithAnswers$.subscribe((data)=>{
    //   this.questionsWithAnswers=data;
    //   // console.log(data);
    // });

    this.authService.isLogged$.subscribe((res)=>{
      this.isLogged=res;
    })
  }


  
}
