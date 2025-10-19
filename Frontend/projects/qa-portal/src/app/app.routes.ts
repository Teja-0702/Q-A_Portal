import { Routes } from '@angular/router';
import { Signup } from '../signup/signup';
import { Home } from '../home/home';
import { Login } from '../login/login';
import { Main } from '../main/main';
import { createComponent } from '@angular/core';
import { CreateComponent } from '../create-component/create-component';
import { Profilepage } from '../profilepage/profilepage';
import { AdminRoleStatusView } from '../admin-role-status-view/admin-role-status-view';
import { AdminContributionStatusView } from '../admin-contribution-status-view/admin-contribution-status-view';
import { UsersList } from '../users-list/users-list';
import { Activity } from '../activity/activity';
import { AuthGuard } from './guards/auth-guard';
import { RoleGuard } from './guards/role-guard';
import { ContributionGuard } from './guards/contribution-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  {
    path: 'home',
    component: Home,
    children: [
      { path: '', redirectTo: 'main', pathMatch: 'full' },
      { path: 'main', component: Main },
      { path: 'profile', component: Profilepage,canActivate: [AuthGuard] },
      { path: 'create', component: CreateComponent,canActivate: [AuthGuard,ContributionGuard] },
      { path: 'role-approvals', component: AdminRoleStatusView,canActivate: [AuthGuard,RoleGuard] },
      { path: 'contribution-approvals', component: AdminContributionStatusView,canActivate: [AuthGuard,RoleGuard] },
      {path:'users-list',component:UsersList,canActivate: [AuthGuard,RoleGuard]},
      {path:'activity',component:Activity,canActivate: [AuthGuard]}
    ]
  },
  { path: 'login', component: Login },
  { path: 'signup', component: Signup },
  { path: '**', redirectTo: 'home' }
];
