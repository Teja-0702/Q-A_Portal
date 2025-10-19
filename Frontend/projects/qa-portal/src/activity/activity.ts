import { Component } from '@angular/core';
import { UsersList } from '../users-list/users-list';
import { UserService } from '../app/services/user.service';
import { User } from '../app/Types/User.type';
import { AnswersService } from '../app/services/answers.service';
import { CurrUserAnswer } from '../app/Types/CurrUserAnswer.type';
import { AnswerComponent } from '../answer-component/answer-component';
import { NgFor, NgIf } from '@angular/common';
import { CurrUserAnswerComponent } from '../curr-user-answer/curr-user-answer';

@Component({
  selector: 'app-activity',
  imports: [NgFor, CurrUserAnswerComponent,NgIf],
  templateUrl: './activity.html',
  styleUrl: './activity.css'
})
export class Activity {
  private currUser: User | null = null;
  public answers: CurrUserAnswer[] = [];
  constructor(private userService: UserService, private answerService: AnswersService) {

  }
  ngOnInit() {

      this.answerService.getAnswersOfCurrentUser();
    this.answerService.currUserAnswers$.subscribe((res) => {
      this.answers = res;
    })
  }
  onMessageReceived(ansId: number) {
    var updatedAns = this.answers.filter(a => a.id != ansId);
    this.answerService.updateCurrUserAnswers(updatedAns);
  }
}
