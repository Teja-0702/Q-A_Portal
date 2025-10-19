import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import { UserService } from '../app/services/user.service';
import { AnswersService } from '../app/services/answers.service';
import { CurrUserAnswer } from '../app/Types/CurrUserAnswer.type';
import { User } from '../app/Types/User.type';
import { NgIf } from '@angular/common';

@Component({
  selector: 'app-curr-user-answer',
  imports: [NgIf],
  templateUrl: './curr-user-answer.html',
  styleUrl: './curr-user-answer.css'
})
export class CurrUserAnswerComponent {
  // private currUser: User | null = null;
  @Output() messageEvent = new EventEmitter<number>();
  @Input() answer!: CurrUserAnswer;
  isEditingAnswer: boolean = false;
  @ViewChild('AnswerContent') answerContent!: ElementRef<HTMLDivElement>;
  constructor(private userService: UserService, private answerService: AnswersService) {
    // this.userService.currentUser$.subscribe((user) => {
    //   this.currUser = user;
    // })
  }
   sendMessageToParent(): void {
    this.messageEvent.emit(this.answer.id); 
  }
     startAnswerEdit(): void {
    this.isEditingAnswer = true;
    setTimeout(() => {
      this.answerContent.nativeElement.focus();
    }, 100);
  }

  saveAnswerEdit(): void {
    // console.log("answer editing started");
    // if (!currAnswer || !this.answerContent) return;
    // console.log("answer editing started");
    const newContent = this.answerContent.nativeElement.innerHTML.trim();
    console.log("new content:", newContent);
    this.answer.content = newContent;
    if (this.answer.id != undefined)
      this.answerService.patchAnswer(this.answer.id, newContent).subscribe({
        next: () => {
          // this.questionService.getAllQuestionsWithAnswers();
          // this.sendMessageToParent();
          this.isEditingAnswer = false;
          console.log('Saved:', this.answer.content);
        },
        error: (error) => {
          console.log("answer couldnt be edited");
          alert(error);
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
