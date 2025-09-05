import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { IftaLabelModule } from 'primeng/iftalabel';
import { Register } from '../../core/model/register';
import { PasswordModule } from 'primeng/password';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'app-register',
  templateUrl: 'register.component.html',
  imports: [RouterLink, IftaLabelModule, ReactiveFormsModule, PasswordModule, ButtonModule],
})
export class RegisterComponent {
  register: Register = {
    userName: '',
    email: '',
    password: '',
  };
  private fb = inject(FormBuilder);

  registerForm = this.fb.group({
    userName: [this.register.userName, Validators.required],
    email: [this.register.email, Validators.required],
    password: [this.register.password, Validators.minLength(8)],
  });

  onSubmit() {
    console.log(this.registerForm.value);
  }
}
