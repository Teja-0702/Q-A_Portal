import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, catchError, Subject, tap } from 'rxjs';
import { LoginResponse } from '../Types/LoginResponse.type';
import { UserService } from './user.service';
import { Signalr } from './signalr';
import {baseUrl} from "../../Assets/Config.json";
@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private isLoggedSubject=new BehaviorSubject<boolean>(!!this.getToken());
  public isLogged$=this.isLoggedSubject.asObservable();

  constructor(private http: HttpClient,private userService:UserService,private signalr:Signalr) {
    this.isLogged$.subscribe((data)=>{
      console.log(data);
      signalr.userUpdated.subscribe((res)=>{
      if(res==0)
      {
        this.getRefreshToken();
      }
      console.log("token is changed");
    })
    })
  }
  login(email: string, password: string) {
     const body = { email, password };

    return this.http.post<LoginResponse>(baseUrl+"/User/login", body).pipe(
      tap(response => {
        // ✅ Save token to localStorage (or your preferred storage)
        sessionStorage.setItem('authToken', response.AccessToken); // adjust based on your response structure
        // sessionStorage.setItem('refreshToken',response.RefreshToken);
        // // ✅ STOP any existing SignalR connection (cleanup)
        // this.signalr.stopConnection();

        // // ✅ START new authenticated SignalR connection
        // this.signalr.startConnection();
      }),
      catchError(error => {
        console.error('Login failed:', error);
        throw error; // Re-throw so component can handle it
      })
    );
  }
  signup(name:string,email: string, password: string) {
    const body = { name,email, password };
     return this.http.post<LoginResponse>(baseUrl+'/User/register', body).pipe(
      catchError(error => {
        console.error('Signup failed:', error);
        throw error; 
      })
    );
  }
    getRefreshToken(){
      this.http.get<LoginResponse>(baseUrl+"/User/refreshtoken").subscribe((res)=>{
        this.userService.setCurrentUser(res.user);
        this.saveToken(res.AccessToken);
      })
    }
  //   isRefreshTokenValid(): boolean {
  //   const tokens = sessionStorage.getItem("refreshToken");
  //   return tokens !== null && new Date() < tokens.refreshTokenExpiry;
  // }
  isAuthenticated():boolean{
    return sessionStorage.getItem("authToken")==null?false:true;
  }
  saveToken(token: string): void {
    sessionStorage.setItem('authToken', token);
  }
  getToken(): string | null {
    return sessionStorage.getItem('authToken');
  }
  logout(): void {
    sessionStorage.removeItem('authToken');
    this.userService.removeCurrentUser();
  }
  updateLogInStatus(status:boolean): void {
    console.log(status);
    this.isLoggedSubject.next(!!this.getToken())
    console.log(this.isLoggedSubject.value);
  }
}
