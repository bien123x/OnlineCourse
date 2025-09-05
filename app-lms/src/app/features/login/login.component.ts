import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IftaLabelModule } from 'primeng/iftalabel';
import { FormsModule } from '@angular/forms';
import { Login } from '../../core/model/login';
import { ButtonModule } from 'primeng/button';
// import { JsonPipe } from '@angular/common';
import { PasswordModule } from 'primeng/password';
import { AuthService } from '../../core/service/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: 'login.component.html',
  imports: [RouterLink, IftaLabelModule, FormsModule, ButtonModule, PasswordModule],
})
export class LoginComponent {
  login: Login = {
    userName: 'admin',
    password: '123',
  };

  private authService = inject(AuthService);

  onSubmit() {
    this.authService.loginUser(this.login);
  }
}
