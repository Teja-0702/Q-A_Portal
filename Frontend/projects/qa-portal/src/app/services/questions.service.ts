import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Question } from '../Types/Question.type';
import { AuthService } from './auth.service';
import {baseUrl} from "../../Assets/Config.json";
@Injectable({
  providedIn: 'root'
})
export class QuestionsService {
  private questionsSubject = new Subject<Question[]>();
  public questions$ = this.questionsSubject.asObservable();

  constructor(private http:HttpClient,private authService:AuthService) {
  }
  getAllQuestions():void{
    this.http.get<Question[]>(baseUrl+"/Question/questions-with-users").subscribe((data)=>{
      this.questionsSubject.next(data);
      console.log(data);
    });
  }
  updateQuestions(questions:Question[]){
    this.questionsSubject.next(questions);
  }
  postQuestion(content:string,userId:number){
    const body={content,userId};
    return this.http.post(baseUrl,body);
  }
  patchQuestion(id:number,content:string,userId:number){
    this.http.patch(`${baseUrl}/Question/${id}`,{content,userId}).subscribe(()=>{
      console.log("question editing is successful!");
    });
  }
  ToggleCoversation(questionId:number){
    return this.http.patch(`${baseUrl}/Question/${questionId}/toggle-conversation`,{});
  }
  deleteQuestion(id:number){
    return this.http.delete(`${baseUrl}/${id}`);
  }
}
