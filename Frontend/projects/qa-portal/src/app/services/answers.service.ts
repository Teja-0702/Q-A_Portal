import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Answer } from '../Types/Answer.type';
import { ArrayType } from '@angular/compiler';
import { CurrUserAnswer } from '../Types/CurrUserAnswer.type';
import { BehaviorSubject } from 'rxjs';
import {baseUrl} from "../../Assets/Config.json";
@Injectable({
  providedIn: 'root'
})
export class AnswersService {
  private currUserAnswersSubject = new BehaviorSubject<CurrUserAnswer[]>([]);
  public currUserAnswers$ = this.currUserAnswersSubject.asObservable();
  constructor(private http: HttpClient) { }
  getAnswersWithQuestionId(questionId: number) {
    return this.http.get<Answer[]>(`${baseUrl}/Answer/questions/${questionId}`);
  }
  getAnswersOfCurrentUser() {
    this.http.get<CurrUserAnswer[]>(`${baseUrl}/Answer/my-responses`).subscribe((res) => {
      this.currUserAnswersSubject.next(res);
    })
  }
  updateCurrUserAnswers(answers: CurrUserAnswer[]) {
    this.currUserAnswersSubject.next(answers);
  }
  postAnswer(content: string, questionId: number, userId: number) {
    const body = { content, questionId, userId };
    return this.http.post(baseUrl, body);
  }
  patchAnswer(id: number, content: string) {
    console.log(id,content);
    return this.http.patch(`${baseUrl}/Answer/${id}`, { id, content });
  }
  deleteAnswerWithId(id: number) {
    return this.http.delete(`${baseUrl}/Answer/${id}`);
  }
}
