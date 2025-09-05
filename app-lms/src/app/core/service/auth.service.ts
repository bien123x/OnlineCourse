import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Login } from '../model/login';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  loginUser(login: Login) {
    this.http
      .post<{ token: string; permissions: string[] }>('http://localhost:5076/api/Auth/login', login)
      .subscribe({
        next: (res) => {
          this.setToken(res.token);

          this.router.navigate(['/identity/user']);
        },
        error: (err) => {
          console.log(err.status);
        },
      });
  }

  getToken(): string | null {
    return localStorage.getItem('access_token');
  }

  setToken(token: string) {
    localStorage.setItem('access_token', token);
  }
}
