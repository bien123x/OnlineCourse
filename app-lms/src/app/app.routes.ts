import { Routes } from '@angular/router';
import { LoginComponent } from './features/login/login.component';
import { HomeComponent } from './features/home/home.component';
import { AccountComponent } from './features/account/account.component';
import { IdentityComponent } from './features/identity/identity.component';
import { UserComponent } from './features/user/user.component';
import { RegisterComponent } from './features/register/register.component';
import { RoleComponent } from './features/role/role.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  {
    path: 'account',
    component: AccountComponent,
    children: [
      { path: 'login', component: LoginComponent },
      { path: 'register', component: RegisterComponent },
      { path: '', redirectTo: 'login', pathMatch: 'full' },
    ],
  },
  {
    path: 'identity',
    component: IdentityComponent,
    children: [
      { path: 'user', component: UserComponent },
      { path: 'role', component: RoleComponent },
      { path: '', redirectTo: 'user', pathMatch: 'full' },
    ],
  },
  { path: '**', component: HomeComponent },
];
