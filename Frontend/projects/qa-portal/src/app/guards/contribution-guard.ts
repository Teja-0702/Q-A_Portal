// src/app/guards/auth.guard.ts
import { Injectable } from '@angular/core';
import {
  CanActivate,
  ActivatedRouteSnapshot,
  RouterStateSnapshot,
  Router,
  UrlTree
} from '@angular/router';
import { Observable } from 'rxjs';
import { AuthService } from '../services/auth.service'; // your auth service
import { UserService } from '../services/user.service';
import { User } from '../Types/User.type';
import { UserRole } from '../Enums/UserRole';

@Injectable({
  providedIn: 'root'
})
export class ContributionGuard implements CanActivate {
  private currUser:User|null=null;
  constructor(private authService: AuthService, private router: Router,private userService:UserService) {
    userService.currentUser$.subscribe((user)=>{
      this.currUser=user;
    })
  }

  canActivate(
    next: ActivatedRouteSnapshot,
    state: RouterStateSnapshot
  ): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {

    if (this.currUser?.isContributor) {
      return true; 
    } else {
      alert("You dont have contribution rights!!");
      return this.router.createUrlTree(['/home/main'], {
        queryParams: { returnUrl: state.url }
      });
    }
  }
}