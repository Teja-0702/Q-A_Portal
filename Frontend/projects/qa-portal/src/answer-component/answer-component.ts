import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import { Answer } from '../app/Types/Answer.type';
import { AnswersService } from '../app/services/answers.service';
import { QuestionsService } from '../app/services/questions.service';
import { AuthService } from '../app/services/auth.service';
import { UserService } from '../app/services/user.service';
import { User } from '../app/Types/User.type';
import { NgIf } from '@angular/common';
import { UserRole } from '../app/Enums/UserRole';
import { RequestStatus } from '../app/Enums/RequestStatus';

@Component({
  selector: 'app-answer-component',
  imports: [NgIf],
  templateUrl: './answer-component.html',
  styleUrl: './answer-component.css'
})
export class AnswerComponent {

  readonly UserRole=UserRole;
  
  @Input() answer!:Answer;
  @Input() questionId!:number;
   @ViewChild('AnswerContent') answerContent!: ElementRef<HTMLDivElement>;
   @Output() messageEvent = new EventEmitter<boolean>();
   currUser:User|null=null;
   isLogged:boolean=false;
   isEditingAnswer = false;
  constructor(private answerService:AnswersService,private questionService:QuestionsService,private userService: UserService, private authService: AuthService){

  }
    ngOnInit(): void {
    this.userService.currentUser$.subscribe((data) => {
      this.currUser = data;
      // console.log("curruser in conversation component",this.currUser);
    });

    this.authService.isLogged$.subscribe((data) => {
      this.isLogged = data;
      console.log("user is logged:", data);
    })


  }

   sendMessageToParent(): void {
    this.messageEvent.emit(true); 
  }
    startAnswerEdit(): void {
    this.isEditingAnswer = true;
    setTimeout(() => {
      this.answerContent.nativeElement.focus();
    }, 100);
  }

  // Save edited content
  saveAnswerEdit(currAnswer: Answer): void {
        console.log("answer editing started");
    if (!currAnswer || !this.answerContent) return;
        console.log("answer editing started");
    const newContent = this.answerContent.nativeElement.innerHTML.trim();
    console.log("new content:", newContent);
    currAnswer.content = newContent;
    if (currAnswer.id != undefined)
      this.answerService.patchAnswer(currAnswer.id, newContent).subscribe({
        next: () => {
          // this.questionService.getAllQuestionsWithAnswers();
          this.sendMessageToParent();
          this.isEditingAnswer = false;
          console.log('Saved:', currAnswer.content);
        },
        error: (error) => {
          console.log("answer couldnt be edited");
          alert("answer couldnt be edited");
        }
      });
  }

  // Cancel editing (discard changes)
  cancelAnswerEdit(): void {
    this.isEditingAnswer = false;
  }
  deleteAnswer(id: number) {
    this.answerService.deleteAnswerWithId(id).subscribe({
      next: () => {
        console.log("answer is successfully deleted", id);
        this.sendMessageToParent();
        // this.questionService.getAllQuestionsWithAnswers();
      },
      error: (error) => {
        console.log(error);
        alert(`answer with id:${id} couldnt be deleted`);
      }
    });

  }

}
