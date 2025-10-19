import { Component, ElementRef, Input, ViewChild } from '@angular/core';
import { FormsModule, NgForm, NgModel } from '@angular/forms';
import { QuestionsService } from '../app/services/questions.service';
import { Question } from '../app/Types/Question.type';
import { UserService } from '../app/services/user.service';
import { User } from '../app/Types/User.type';
import { AuthService } from '../app/services/auth.service';
import { JsonPipe, NgFor, NgIf } from '@angular/common';
import { QuestionWithAnswer } from '../app/Types/QuestionWithAnswer.type';
import { Answer } from '../app/Types/Answer.type';
import { AnswersService } from '../app/services/answers.service';
import { AnswerComponent } from '../answer-component/answer-component';
import { RequestStatus } from '../app/Enums/RequestStatus';
import { UserRole } from '../app/Enums/UserRole';

@Component({
  selector: 'app-conversation',
  providers: [],
  imports: [FormsModule, NgIf, NgFor, JsonPipe, AnswerComponent],
  templateUrl: './conversation.html',
  styleUrl: './conversation.css'
})
export class Conversation {
  readonly RequestStatus = RequestStatus;
  readonly UserRole = UserRole;

  @Input() question!: Question;

  answers: Answer[] = [];
  currUser: User | null = null;
  isLogged: boolean = false;
  isEditingQuestion = false;
  isOpen: boolean = true;
  content: string = "";
  isTextareaFocused: boolean = false; 

  @ViewChild('questionContent') questionContent!: ElementRef<HTMLDivElement>;

  constructor(private userService: UserService, private authService: AuthService, private questionService: QuestionsService, private answerService: AnswersService) {

  }

  ngOnInit(): void {
    this.userService.currentUser$.subscribe((data) => {
      this.currUser = data;
    });

    this.authService.isLogged$.subscribe((data) => {
      this.isLogged = data;
      if(this.isLogged==true){
        this.answerService.getAnswersWithQuestionId(this.question.id).subscribe((data) => {
        this.answers = data;
        console.log(this.answers);
      })
      }
      
      console.log("user is logged:", data);
    })      
    this.isOpen = this.question.isOpen;
    console.log(this.isOpen);
  }

  // Helper to check if user can edit
  // get canEdit(): boolean {
  //   if (!this.currUser || !this.currentQuestion) return false;
  //   return (
  //     this.currUser.role === 'admin' ||
  //     this.currUser.id === this.currentQuestion.user.id
  //   );
  // }

  // Start editing
  startQuestionEdit(): void {
    this.isEditingQuestion = true;
    setTimeout(() => {
      this.questionContent.nativeElement.focus();
    }, 100);
  }

  // Save edited content
  saveQuestionEdit(): void {
    if (!this.questionContent) return;
    const newContent = this.questionContent.nativeElement.innerHTML.trim();
    console.log("new content:", newContent);
    // this.currentQuestion.content = this.sanitizer.bypassSecurityTrustHtml(newContent);
    this.question.content = newContent;
    if (this.question.id != undefined)
      this.questionService.patchQuestion(this.question.id, newContent, this.question.user.id);
    this.isEditingQuestion = false;
    console.log('Saved:', this.question.content);
  }

  // Cancel editing (discard changes)
  cancelQuestionEdit(): void {
    this.isEditingQuestion = false;
  }

  postAnswer(form: NgForm) {
    console.log('Answer submitted:', this.currUser);
    if (form.valid && this.currUser != null) {
      const { content } = form.value;
      console.log('Answer submitted:');
      console.log(form.value);
      console.log(this.question.id);
      this.answerService.postAnswer(content, this.question.id, this.currUser.id).subscribe({
        next: () => {
          this.answerService.getAnswersWithQuestionId(this.question.id).subscribe((data) => {
            this.answers = data;
            form.resetForm();
            // console.log(this.answers);
          })
        },
        error: (error) => {
          alert(error.msg);
          console.log(form.value);
          alert('couldnt post the answer try again!');
        }
      });
    }
  }


  deleteQuestion(id: number | undefined): void {
    if (id != undefined)
      this.questionService.deleteQuestion(id).subscribe({
        next: () => {
          console.log("question is successfully deleted");
          this.questionService.getAllQuestions();
        },
        error: () => {
          alert("question couldnt be deleted");
        }
      })
  }

  onMessageReceived(msg: boolean) {
    if (this.question.id != undefined)
      this.answerService.getAnswersWithQuestionId(this.question.id).subscribe((data) => {
        this.answers = data;
        console.log(this.answers);
      })
  }

  ToggleConversation() {
    // this.isConversationActive=false;
    this.questionService.ToggleCoversation(this.question.id).subscribe({
      next: () => {
        this.question.isOpen = !this.question.isOpen;
        this.isOpen = this.question.isOpen;
        console.log(this.isOpen);
      },
      error: (error) => {
        console.log(error);
      }
    });
  }
}
