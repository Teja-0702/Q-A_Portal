import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Home } from '../home/home';
import { Signup } from '../signup/signup';
import { Login } from '../login/login';
import { Activity } from '../activity/activity';
import { Signalr } from './services/signalr';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet,Home,Signup,Login,Activity],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('QA_Portal');
  constructor(private signalrService:Signalr){}
  ngOnInit(){
    // this.signalrService.startConnection();
  }
  ngOnDestroy(){
    // this.signalrService.stopConnection();
  }
}
